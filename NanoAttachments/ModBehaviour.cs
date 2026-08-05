using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Duckov.Economy;
using Duckov.Modding;
using Duckov.Utilities;
using ItemStatsSystem;
using ItemStatsSystem.Stats;
using SodaCraft.Localizations;
using UnityEngine;

namespace NanoAttachments;

public class ModBehaviour : ModBehaviour
{
	private class NanoDef
	{
		public string Id;

		public string Name;

		public string DisplayName;

		public string Desc;

		public string Template;

		public string IconName;

		public string[] ExtraTags;

		public int ScopeIngredient;

		public (string key, ModifierType type, float val)[] Buffs;

		public string[] LocNames;

		public string[] LocDescs;
	}

	private const int ROBOT_ID = 121;

	private const int PARTS_ID = 663;

	private const int SCOPE_8X_ID = 569;

	private const int SCOPE_QUICK_ID = 572;

	private const int SCOPE_DIGIT_ID = 570;

	private const int SCOPE_REDDOT_ID = 573;

	private const int SCOPE_HOLO_ID = 571;

	private const int L_CN = 0;

	private const int L_EN = 1;

	private const int L_KR = 2;

	private const int L_JP = 3;

	private static readonly string[] ALL_GUN_TYPES = new string[6] { "GunType_AR", "GunType_BR", "GunType_PST", "GunType_SHT", "GunType_SMG", "GunType_SNP" };

	private readonly NanoDef[] Defs = new NanoDef[10]
	{
		new NanoDef
		{
			Id = "Nano_Grip",
			Name = "Nano_Grip",
			DisplayName = "纳米握把",
			Desc = "来自高等文明的纳米枪口装置，能识别武器类型以及握持姿势，从而快速变形达到最佳适配。内置有力场稳定系统，可极大减少后坐力。\n\"纳米科技，小鸭子\"",
			Template = "Grip_ALL_REC_3",
			IconName = "Pfb_Acc_Grip_ALL_REC_2_1",
			ExtraTags = new string[2] { "Accessory", "Grip" },
			Buffs = new(string, ModifierType, float)[7]
			{
				("RecoilScaleV", (ModifierType)100, -0.3f),
				("RecoilScaleH", (ModifierType)100, -0.3f),
				("ADSTime", (ModifierType)100, -0.5f),
				("ShootSpeed", (ModifierType)100, 0.2f),
				("Damage", (ModifierType)100, 0.1f),
				("ScatterFactor", (ModifierType)100, -0.35f),
				("MoveSpeedMultiplier", (ModifierType)100, 0.1f)
			},
			LocNames = new string[4] { "纳米握把", "Nano Grip", "나노 그립", "ナノグリップ" },
			LocDescs = new string[4] { "来自高等文明的纳米枪口装置，能识别武器类型以及握持姿势，从而快速变形达到最佳适配。内置有力场稳定系统，可极大减少后坐力。\n\"纳米科技，小鸭子\"", "A nano device from an advanced civilization that recognizes weapon types and grip posture, instantly reshaping for the perfect fit. A built-in force-field stabilization system greatly reduces recoil.\n\"Nano tech, little duck!\"", "고등 문명의 나노 장치로, 무기 종류와 파지 자세를 인식해 최적의 형태로 변형됩니다. 내장된 역장 안정화 시스템이 반동을 크게 줄여줍니다.\n\"나노 테크, 꼬마 오리!\"", "高度な文明のナノ装置。武器の種類と握り方を認識し、最適な形に変形する。内蔵の力場安定システムが反動を大幅に軽減する。\n「ナノテク、ちっちゃなアヒル」" }
		},
		new NanoDef
		{
			Id = "Nano_Mag",
			Name = "Nano_Mag",
			DisplayName = "纳米弹夹",
			Desc = "来自高等文明的纳米空间装置，能识别武器类型以及弹药种类，从而快速变形达到最佳适配。内置有空间压缩系统，看上去小巧的装置，载弹量却惊人的大。\n\"纳米科技，小鸭子\"",
			Template = "Magazine_AR_CAP_3",
			IconName = "Pfb_Magazine_BR_CAP_2_1",
			ExtraTags = new string[2] { "Accessory", "Magazine" }.Concat(ALL_GUN_TYPES).ToArray(),
			Buffs = new(string, ModifierType, float)[3]
			{
				("ReloadTime", (ModifierType)100, -0.5f),
				("ScatterRecoverADS", (ModifierType)100, 0.3f),
				("Capacity", (ModifierType)100, 1.5f)
			},
			LocNames = new string[4] { "纳米弹夹", "Nano Magazine", "나노 탄창", "ナノマガジン" },
			LocDescs = new string[4] { "来自高等文明的纳米空间装置，能识别武器类型以及弹药种类，从而快速变形达到最佳适配。内置有空间压缩系统，看上去小巧的装置，载弹量却惊人的大。\n\"纳米科技，小鸭子\"", "A nano spatial device from an advanced civilization that recognizes weapon types and ammo, reshaping for the perfect fit. Built-in space compression packs an astonishing amount of ammo into a tiny frame.\n\"Nano tech, little duck!\"", "고등 문명의 나노 공간 장치. 무기 종류와 탄약을 인식해 최적의 형태로 변형됩니다. 내장된 공간 압축 시스템 덕분에 작은 몸체에 놀라운 양의 탄약이 들어갑니다.\n\"나노 테크, 꼬마 오리!\"", "高度な文明のナノ空間装置。武器の種類と弾薬を認識し、最適な形に変形する。内蔵の空間圧縮システムにより、小さな筐体に驚異的な装弾数を誇る。\n「ナノテク、ちっちゃなアヒル」" }
		},
		new NanoDef
		{
			Id = "Nano_Muzzle",
			Name = "Nano_Muzzle",
			DisplayName = "纳米枪口",
			Desc = "来自高等文明的纳米枪口装置，能识别武器类型以及弹药口径，从而快速变形达到最佳适配。内置有气体固定装置以及电磁加速装置。气体固定装置能在开枪时，瞬间抽空周围的多余气体，造成小区域的真空，不仅能减小后坐力，还能极大地阻止声音传播；电磁加速装置能在极短的时间内加速出膛的子弹，从而大大增加子弹速度，射程和伤害。\n\"纳米科技，小鸭子\"",
			Template = "Muzzle_AR_REC_1",
			IconName = "Pfb_Muzzle_SHT_SIL_1_1",
			ExtraTags = new string[2] { "Accessory", "Muzzle" }.Concat(ALL_GUN_TYPES).ToArray(),
			Buffs = new(string, ModifierType, float)[7]
			{
				("RecoilScaleV", (ModifierType)100, -0.3f),
				("RecoilScaleH", (ModifierType)100, -0.3f),
				("ScatterFactorADS", (ModifierType)100, -0.4f),
				("Damage", (ModifierType)100, 0.1f),
				("BulletDistance", (ModifierType)100, 0.5f),
				("SoundRange", (ModifierType)100, -0.8f),
				("BulletSpeed", (ModifierType)100, 0.2f)
			},
			LocNames = new string[4] { "纳米枪口", "Nano Muzzle", "나노 총구", "ナノマズル" },
			LocDescs = new string[4] { "来自高等文明的纳米枪口装置，能识别武器类型以及弹药口径，从而快速变形达到最佳适配。内置有气体固定装置以及电磁加速装置。气体固定装置能在开枪时，瞬间抽空周围的多余气体，造成小区域的真空，不仅能减小后坐力，还能极大地阻止声音传播；电磁加速装置能在极短的时间内加速出膛的子弹，从而大大增加子弹速度，射程和伤害。\n\"纳米科技，小鸭子\"", "A nano muzzle device from an advanced civilization that recognizes weapon types and calibers, reshaping for the perfect fit. Its gas-sealing system evacuates gas the moment you fire, creating a vacuum that reduces recoil and blocks sound; its electromagnetic accelerator boosts bullet velocity, range and damage.\n\"Nano tech, little duck!\"", "고등 문명의 나노 총구 장치. 무기 종류와 구경을 인식해 최적의 형태로 변형됩니다. 내장된 가스 고정 장치는 발사 순간 주변 가스를 빨아들여 진공을 만들어 반동을 줄이고 소리를 차단하며, 전자기 가속 장치는 탄속·사거리·대미지를 크게 높입니다.\n\"나노 테크, 꼬마 오리!\"", "高度な文明のナノマズル装置。武器の種類と口径を認識し、最適な形に変形する。内蔵のガス固定装置は発射時に周囲のガスを瞬時に吸引し、真空を作って反動を軽減し音の伝播を遮断。電磁加速装置は弾速・射程・ダメージを大幅に向上させる。\n「ナノテク、ちっちゃなアヒル」" }
		},
		new NanoDef
		{
			Id = "Nano_Stock",
			Name = "Nano_Stock",
			DisplayName = "纳米枪托",
			Desc = "来自高等文明的纳米枪托装置。内置有反冲减震装置，由微型核聚变反应堆供能，能在开枪的瞬间抵消部分后坐力，却不影响子弹的威力，你的肩膀受到的冲击就像npy开心地撞进你怀里一样，简直令人惊叹。\n\"纳米科技，小鸭子\"",
			Template = "Stock_AR_REC_1",
			IconName = "Pfb_Stock_SNP_SCA_2_1",
			ExtraTags = new string[3] { "Accessory", "Stock", "GunType_AR" },
			Buffs = new(string, ModifierType, float)[4]
			{
				("RecoilScaleV", (ModifierType)100, -0.3f),
				("RecoilScaleH", (ModifierType)100, -0.3f),
				("ScatterFactorADS", (ModifierType)100, -0.4f),
				("ScatterFactor", (ModifierType)100, -0.35f)
			},
			LocNames = new string[4] { "纳米枪托", "Nano Stock", "나노 개머리판", "ナノストック" },
			LocDescs = new string[4] { "来自高等文明的纳米枪托装置。内置有反冲减震装置，由微型核聚变反应堆供能，能在开枪的瞬间抵消部分后坐力，却不影响子弹的威力，你的肩膀受到的冲击就像npy开心地撞进你怀里一样，简直令人惊叹。\n\"纳米科技，小鸭子\"", "A nano stock from an advanced civilization. Its recoil-dampening system, powered by a micro fusion reactor, cancels out recoil the instant you fire—without reducing stopping power. The kick feels like a loved one happily leaping into your arms.\n\"Nano tech, little duck!\"", "고등 문명의 나노 개머리판. 마이크로 핵융합로로 구동되는 반동 완충 장치가 발사 순간 반동을 상쇄하지만 위력은 그대로입니다. 어깨에 오는 충격은 마치 연인이 반갑게 뛰어드는 것처럼 부드럽습니다.\n\"나노 테크, 꼬마 오리!\"", "高度な文明のナノストック。マイクロ核融合炉で駆動する反動緩和装置が発射の瞬間に反動を打ち消し、威力はそのまま。肩に伝わる衝撃は、大切な人が嬉しそうに飛び込んでくるかのようだ。\n「ナノテク、ちっちゃなアヒル」" }
		},
		new NanoDef
		{
			Id = "Nano_Laser",
			Name = "Nano_Laser",
			DisplayName = "纳米激光",
			Desc = "来自高等文明的激光装置。配合上纳米瞄具，简直比锁头挂还恐怖。\n\"纳米科技，小鸭子\"",
			Template = "Tec_Laser_ADS_2",
			IconName = "Pfb_Tec_Laser_SCA_2_1",
			ExtraTags = new string[2] { "Accessory", "TecEquip" },
			Buffs = new(string, ModifierType, float)[6]
			{
				("ADSTime", (ModifierType)100, -0.3f),
				("MaxScatterADS", (ModifierType)100, -0.2f),
				("MaxScatter", (ModifierType)100, -0.2f),
				("CritDamageFactor", (ModifierType)0, 0.2f),
				("MoveSpeedMultiplier", (ModifierType)100, 0.1f),
				("ScatterFactor", (ModifierType)100, -0.25f)
			},
			LocNames = new string[4] { "纳米激光", "Nano Laser", "나노 레이저", "ナノレーザー" },
			LocDescs = new string[4] { "来自高等文明的激光装置。配合上纳米瞄具，简直比锁头挂还恐怖。\n\"纳米科技，小鸭子\"", "A laser device from an advanced civilization. Combined with a nano scope, it's scarier than an aimbot.\n\"Nano tech, little duck!\"", "고등 문명의 레이저 장치. 나노 스코프와 함께라면 에임봇보다 무섭습니다.\n\"나노 테크, 꼬마 오리!\"", "高度な文明のレーザー装置。ナノスコープと組み合わせれば、エイムボットよりも恐ろしい。\n「ナノテク、ちっちゃなアヒル」" }
		},
		new NanoDef
		{
			Id = "Nano_Scope_8X",
			Name = "Nano_Scope_8X",
			DisplayName = "纳米八倍镜",
			Desc = "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"",
			Template = "Scope_SNP_8X_1",
			ScopeIngredient = 569,
			ExtraTags = new string[2] { "Accessory", "Scope" },
			Buffs = new(string, ModifierType, float)[2]
			{
				("ADSAimDistanceFactor", (ModifierType)0, 3f),
				("BulletDistance", (ModifierType)100, 0.2f)
			},
			LocNames = new string[4] { "纳米八倍镜", "Nano 8x Scope", "나노 8배율 조준경", "ナノ8倍スコープ" },
			LocDescs = new string[4] { "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"", "A nano scope from an advanced civilization. Aiming has never felt this easy—it's like having an aimbot.\n\"A little aimbot doesn't count as cheating!\"", "고등 문명의 나노 조준경. 조준 경험이 크게 향상됩니다——마치 에임봇을 켠 것처럼.\n\"살짝 에임봇은 치트가 아니다!\"", "高度な文明のナノスコープ。照準体験が大幅に向上——まるでエイムボットを入れたかのよう。\n「ちょっとのエイムボットはチートじゃない」" }
		},
		new NanoDef
		{
			Id = "Nano_Scope_Quick",
			Name = "Nano_Scope_Quick",
			DisplayName = "纳米快速瞄具",
			Desc = "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"",
			Template = "Scope_All_Long_1",
			ScopeIngredient = 572,
			ExtraTags = new string[2] { "Accessory", "Scope" },
			Buffs = new(string, ModifierType, float)[2]
			{
				("ADSAimDistanceFactor", (ModifierType)0, 1f),
				("CritDamageFactor", (ModifierType)0, 0.2f)
			},
			LocNames = new string[4] { "纳米快速瞄具", "Nano Quick Scope", "나노 퀵 스코프", "ナノクイックスコープ" },
			LocDescs = new string[4] { "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"", "A nano scope from an advanced civilization. Aiming has never felt this easy—it's like having an aimbot.\n\"A little aimbot doesn't count as cheating!\"", "고등 문명의 나노 조준경. 조준 경험이 크게 향상됩니다——마치 에임봇을 켠 것처럼.\n\"살짝 에임봇은 치트가 아니다!\"", "高度な文明のナノスコープ。照準体験が大幅に向上——まるでエイムボットを入れたかのよう。\n「ちょっとのエイムボットはチートじゃない」" }
		},
		new NanoDef
		{
			Id = "Nano_Scope_Digit",
			Name = "Nano_Scope_Digit",
			DisplayName = "纳米数字瞄具",
			Desc = "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"",
			Template = "Scope_All_Digit_1",
			ScopeIngredient = 570,
			ExtraTags = new string[2] { "Accessory", "Scope" },
			Buffs = new(string, ModifierType, float)[2]
			{
				("ADSAimDistanceFactor", (ModifierType)0, 1f),
				("CritDamageFactor", (ModifierType)0, 0.2f)
			},
			LocNames = new string[4] { "纳米数字瞄具", "Nano Digital Scope", "나노 디지털 스코프", "ナノデジタルスコープ" },
			LocDescs = new string[4] { "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"", "A nano scope from an advanced civilization. Aiming has never felt this easy—it's like having an aimbot.\n\"A little aimbot doesn't count as cheating!\"", "고등 문명의 나노 조준경. 조준 경험이 크게 향상됩니다——마치 에임봇을 켠 것처럼.\n\"살짝 에임봇은 치트가 아니다!\"", "高度な文明のナノスコープ。照準体験が大幅に向上——まるでエイムボットを入れたかのよう。\n「ちょっとのエイムボットはチートじゃない」" }
		},
		new NanoDef
		{
			Id = "Nano_Scope_RedDot",
			Name = "Nano_Scope_RedDot",
			DisplayName = "纳米红点瞄具",
			Desc = "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"",
			Template = "Scope_All_RedDot_1",
			ScopeIngredient = 573,
			ExtraTags = new string[2] { "Accessory", "Scope" },
			Buffs = new(string, ModifierType, float)[2]
			{
				("ADSAimDistanceFactor", (ModifierType)0, 1f),
				("CritDamageFactor", (ModifierType)0, 0.2f)
			},
			LocNames = new string[4] { "纳米红点瞄具", "Nano Red Dot Scope", "나노 레드닷 스코프", "ナノレッドドットスコープ" },
			LocDescs = new string[4] { "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"", "A nano scope from an advanced civilization. Aiming has never felt this easy—it's like having an aimbot.\n\"A little aimbot doesn't count as cheating!\"", "고등 문명의 나노 조준경. 조준 경험이 크게 향상됩니다——마치 에임봇을 켠 것처럼.\n\"살짝 에임봇은 치트가 아니다!\"", "高度な文明のナノスコープ。照準体験が大幅に向上——まるでエイムボットを入れたかのよう。\n「ちょっとのエイムボットはチートじゃない」" }
		},
		new NanoDef
		{
			Id = "Nano_Scope_Holo",
			Name = "Nano_Scope_Holo",
			DisplayName = "纳米全息瞄具",
			Desc = "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"",
			Template = "Scope_All_Holo_1",
			ScopeIngredient = 571,
			ExtraTags = new string[2] { "Accessory", "Scope" },
			Buffs = new(string, ModifierType, float)[2]
			{
				("ADSAimDistanceFactor", (ModifierType)0, 1f),
				("CritDamageFactor", (ModifierType)0, 0.2f)
			},
			LocNames = new string[4] { "纳米全息瞄具", "Nano Holographic Scope", "나노 홀로그램 스코프", "ナノホログラフィックスコープ" },
			LocDescs = new string[4] { "来自高等文明的纳米瞄具，大大提升了瞄准时的体验——就像开了锁头挂一样。\n\"小开不算开\"", "A nano scope from an advanced civilization. Aiming has never felt this easy—it's like having an aimbot.\n\"A little aimbot doesn't count as cheating!\"", "고등 문명의 나노 조준경. 조준 경험이 크게 향상됩니다——마치 에임봇을 켠 것처럼.\n\"살짝 에임봇은 치트가 아니다!\"", "高度な文明のナノスコープ。照準体験が大幅に向上——まるでエイムボットを入れたかのよう。\n「ちょっとのエイムボットはチートじゃない」" }
		}
	};

	private readonly List<Item> _createdItems = new List<Item>();

	private readonly List<string> _createdFormulaIds = new List<string>();

	private readonly List<int> _createdDecomposeIds = new List<int>();

	private bool _cleaned;

	private const bool ENABLE_FORMULAS = true;

	private const bool ENABLE_DECOMPOSE = true;

	private void OnDisable()
	{
		Cleanup();
	}

	private void OnEnable()
	{
	}

	protected override void OnAfterSetup()
	{
		try
		{
			LocalizationManager.OnSetLanguage += OnLanguageChanged;
		}
		catch
		{
		}
		((MonoBehaviour)this).StartCoroutine(DelayedInit());
	}

	private IEnumerator DelayedInit()
	{
		for (int i = 0; i < 20; i++)
		{
			yield return null;
			if (ItemAssetsCollection.Instance?.entries != null && ItemAssetsCollection.Instance.entries.Count > 0)
			{
				Run();
				break;
			}
		}
	}

	private void Run()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DynamicEntry val2 = default(DynamicEntry);
			for (int i = 0; i < Defs.Length; i++)
			{
				Item val = CreateNanoItem(Defs[i], 900000 + i);
				if (!((Object)(object)val == (Object)null))
				{
					bool flag = ItemAssetsCollection.AddDynamicEntry(val);
					bool flag2 = ItemAssetsCollection.TryGetDynamicEntry(val.TypeID, ref val2);
					Debug.Log((object)$"[NanoAttachments] {Defs[i].Name}: TypeID={val.TypeID} add={flag} lookup={flag2}");
					_createdItems.Add(val);
				}
			}
			NanoDef[] defs = Defs;
			foreach (NanoDef def in defs)
			{
				Item val3 = ((IEnumerable<Item>)_createdItems).FirstOrDefault((Func<Item, bool>)((Item it) => ((Object)it).name == def.Name));
				if (!((Object)(object)val3 == (Object)null))
				{
					AddCraftingFormula(def, val3.TypeID);
					AddDecomposeFormula(val3.TypeID, def);
				}
			}
			try
			{
				CraftingFormulaCollection instance = CraftingFormulaCollection.Instance;
				foreach (CraftingFormula entry in instance.Entries)
				{
					if (ItemAssetsCollection.GetMetaData(entry.result.id).tags == null)
					{
						Debug.Log((object)$"[NanoAttachments] BAD FORMULA: id={entry.id} result={entry.result.id} tags=NULL");
					}
				}
				Debug.Log((object)$"[NanoAttachments] formula check done, total={instance.Entries.Count}");
			}
			catch (Exception arg)
			{
				Debug.LogError((object)$"[NanoAttachments] formula check fail: {arg}");
			}
			Debug.Log((object)$"[NanoAttachments] done: {_createdItems.Count}/{Defs.Length} items, {_createdFormulaIds.Count} formulas");
		}
		catch (Exception arg2)
		{
			Debug.LogError((object)$"[NanoAttachments] Run failed: {arg2}");
		}
	}

	private Item CreateNanoItem(NanoDef def, int typeId)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		Item val = FindTemplate(def.Template);
		if ((Object)(object)val == (Object)null)
		{
			Debug.LogWarning((object)("[NanoAttachments] 找不到模板: " + def.Template));
			return null;
		}
		Item val2 = Object.Instantiate<Item>(val);
		((Object)val2).name = def.Name;
		Object.DontDestroyOnLoad((Object)(object)((Component)val2).gameObject);
		SetPrivate(val2, "typeID", typeId);
		SetPrivate(val2, "displayName", def.DisplayName);
		SetPrivate(val2, "value", 100000);
		SetPrivate(val2, "displayQuality", (object)(DisplayQuality)6);
		SetPrivate(val2, "weight", 0.1f);
		if (!string.IsNullOrEmpty(def.IconName))
		{
			Sprite val3 = FindSprite(def.IconName);
			if ((Object)(object)val3 != (Object)null)
			{
				val2.Icon = val3;
			}
			else
			{
				Debug.LogWarning((object)("[NanoAttachments] 找不到图标 " + def.IconName));
			}
		}
		SetTags(val2, def.ExtraTags);
		RegisterLocalization(def);
		ModifierDescriptionCollection modifiers = val2.Modifiers;
		if ((Object)(object)modifiers != (Object)null)
		{
			modifiers.Clear();
			(string, ModifierType, float)[] buffs = def.Buffs;
			for (int i = 0; i < buffs.Length; i++)
			{
				(string, ModifierType, float) tuple = buffs[i];
				ModifierDescription val4 = new ModifierDescription((ModifierTarget)1, tuple.Item1, tuple.Item2, tuple.Item3, false, 0);
				SetField(val4, "display", true);
				modifiers.Add(val4);
			}
			modifiers.ReapplyModifiers();
		}
		return val2;
	}

	private Sprite FindSprite(string spriteName)
	{
		foreach (Entry entry in ItemAssetsCollection.Instance.entries)
		{
			if (!((Object)(object)entry?.prefab == (Object)null))
			{
				Sprite icon = entry.prefab.Icon;
				if ((Object)(object)icon != (Object)null && ((Object)icon).name == spriteName)
				{
					return icon;
				}
			}
		}
		return null;
	}

	private Item FindTemplate(string name)
	{
		foreach (Entry entry in ItemAssetsCollection.Instance.entries)
		{
			if ((Object)(object)entry?.prefab != (Object)null && ((Object)entry.prefab).name == name)
			{
				return entry.prefab;
			}
		}
		return null;
	}

	private static int LangIndex(SystemLanguage lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)lang != 22)
		{
			if ((int)lang != 23)
			{
				if (lang - 40 <= 1)
				{
					return 0;
				}
				return 1;
			}
			return 2;
		}
		return 3;
	}

	private static void RegisterLocalization(NanoDef def)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = LangIndex(LocalizationManager.CurrentLanguage);
			string text = def.LocNames[num] ?? def.DisplayName;
			string text2 = def.LocDescs[num] ?? def.Desc;
			LocalizationManager.SetOverrideText(def.DisplayName, text);
			LocalizationManager.SetOverrideText(def.DisplayName + "_Desc", text2);
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[NanoAttachments] 本地化注册失败: " + ex.Message));
		}
	}

	private void RegisterAllLocalization()
	{
		NanoDef[] defs = Defs;
		for (int i = 0; i < defs.Length; i++)
		{
			RegisterLocalization(defs[i]);
		}
	}

	private void OnLanguageChanged(SystemLanguage lang)
	{
		RegisterAllLocalization();
	}

	private static void SetField(object obj, string fieldName, object value)
	{
		FieldInfo field = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			field.SetValue(obj, value);
		}
	}

	private static void SetPrivate(object obj, string fieldName, object value)
	{
		FieldInfo field = typeof(Item).GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			field.SetValue(obj, value);
		}
		else
		{
			Debug.LogWarning((object)("[NanoAttachments] 字段未找到: " + fieldName));
		}
	}

	private void SetTags(Item item, string[] tagNames)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		FieldInfo field = typeof(Item).GetField("tags", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (!(field == null))
		{
			TagCollection val = (TagCollection)Activator.CreateInstance(typeof(TagCollection), nonPublic: true);
			foreach (string name in tagNames)
			{
				val.Add(MakeTag(name));
			}
			field.SetValue(item, val);
		}
	}

	private Tag MakeTag(string name)
	{
		Tag obj = ScriptableObject.CreateInstance<Tag>();
		((Object)obj).name = name;
		return obj;
	}

	private void AddCraftingFormula(NanoDef def, int resultId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		CraftingFormulaCollection instance = CraftingFormulaCollection.Instance;
		if (!((Object)(object)instance == (Object)null))
		{
			FieldInfo field = ((object)instance).GetType().GetField("list", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field == null))
			{
				List<CraftingFormula> obj = (List<CraftingFormula>)field.GetValue(instance);
				Cost cost = BuildCost(def);
				obj.Add(new CraftingFormula
				{
					id = def.Id,
					result = new ItemEntry
					{
						id = resultId,
						amount = 1
					},
					tags = new string[1] { "WorkBenchAdvanced" },
					cost = cost,
					unlockByDefault = true
				});
				_createdFormulaIds.Add(def.Id);
			}
		}
	}

	private Cost BuildCost(NanoDef def)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (def.ScopeIngredient > 0)
		{
			return new Cost(new(int, long)[3]
			{
				(121, 1L),
				(663, 5L),
				(def.ScopeIngredient, 1L)
			});
		}
		return new Cost(new(int, long)[2]
		{
			(121, 1L),
			(663, 5L)
		});
	}

	private void AddDecomposeFormula(int itemId, NanoDef def)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		DecomposeDatabase instance = DecomposeDatabase.Instance;
		if (!((Object)(object)instance == (Object)null))
		{
			FieldInfo field = ((object)instance).GetType().GetField("entries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field == null))
			{
				DecomposeFormula[] array = (DecomposeFormula[])field.GetValue(instance);
				DecomposeFormula[] array2 = (DecomposeFormula[])(object)new DecomposeFormula[array.Length + 1];
				Array.Copy(array, array2, array.Length);
				array2[array.Length] = new DecomposeFormula
				{
					item = itemId,
					valid = true,
					result = BuildCost(def)
				};
				field.SetValue(instance, array2);
				instance.RebuildDictionary();
				_createdDecomposeIds.Add(itemId);
			}
		}
	}

	private void Cleanup()
	{
		if (_cleaned)
		{
			return;
		}
		_cleaned = true;
		try
		{
			CraftingFormulaCollection instance = CraftingFormulaCollection.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				((List<CraftingFormula>)(((object)instance).GetType().GetField("list", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(instance)))?.RemoveAll((CraftingFormula f) => _createdFormulaIds.Contains(f.id));
			}
			DecomposeDatabase instance2 = DecomposeDatabase.Instance;
			if ((Object)(object)instance2 != (Object)null)
			{
				FieldInfo field = ((object)instance2).GetType().GetField("entries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				DecomposeFormula[] array = (DecomposeFormula[])field?.GetValue(instance2);
				if (array != null)
				{
					DecomposeFormula[] value = array.Where((DecomposeFormula d) => !_createdDecomposeIds.Contains(d.item)).ToArray();
					field.SetValue(instance2, value);
					instance2.RebuildDictionary();
				}
			}
			foreach (Item createdItem in _createdItems)
			{
				ItemAssetsCollection.RemoveDynamicEntry(createdItem);
			}
			_createdItems.Clear();
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[NanoAttachments] Cleanup partial: " + ex.Message));
		}
	}
}
