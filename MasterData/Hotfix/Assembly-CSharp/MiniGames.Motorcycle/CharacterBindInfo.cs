using System.Runtime.CompilerServices;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class CharacterBindInfo : MonoBehaviour
{
	[Header("受击特效点")]
	public Transform hitPoint;

	[Header("道具吸附挂点")]
	public Transform itemAdsorbedPoint;

	[Header("左侧攻击特效")]
	public Transform leftAttackEffect;

	[Header("右侧攻击特效")]
	public Transform rightAttackEffect;

	[Header("左侧碰撞特效")]
	public Transform leftSparkEffect;

	[Header("右侧碰撞特效")]
	public Transform rightSparkEffect;

	[Header("直行尾气特效")]
	public Transform straightExhaustEffect;

	[Header("加速尾气特效")]
	public Transform accelExhaustEffect;

	[Header("减速轮胎摩擦特效")]
	public Transform decelTireFrictionEffect;

	[Header("奥义特效")]
	public Transform crashEffect;

	public Transform attackEffectPoint;

	[CompilerGenerated]
	private EffectTime AJIFCGCCEOA__BackingField;

	[CompilerGenerated]
	private EffectTime CBKPGJDPEOM__BackingField;

	[CompilerGenerated]
	private EffectTime EHDCABIAMGJ__BackingField;

	[CompilerGenerated]
	private EffectTime DLKEHIGPELG__BackingField;

	[CompilerGenerated]
	private EffectTime PJFEFHPLDGB__BackingField;

	[CompilerGenerated]
	private EffectTime JPMDBMNHMOC__BackingField;

	[CompilerGenerated]
	private EffectTime IIOHPFFOMFK__BackingField;

	[CompilerGenerated]
	private EffectTime OEOJACGCIAM__BackingField;

	public EffectTime GBLOFKPKJGM
	{
		[CompilerGenerated]
		get
		{
			return AJIFCGCCEOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AJIFCGCCEOA__BackingField = value;
		}
	}

	public EffectTime PNOFGIINEFJ
	{
		[CompilerGenerated]
		get
		{
			return CBKPGJDPEOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBKPGJDPEOM__BackingField = value;
		}
	}

	public EffectTime BCIANJKCDLF
	{
		[CompilerGenerated]
		get
		{
			return EHDCABIAMGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHDCABIAMGJ__BackingField = value;
		}
	}

	public EffectTime JODIJKILJOC
	{
		[CompilerGenerated]
		get
		{
			return DLKEHIGPELG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLKEHIGPELG__BackingField = value;
		}
	}

	public EffectTime HHCJPOAMCNJ
	{
		[CompilerGenerated]
		get
		{
			return PJFEFHPLDGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PJFEFHPLDGB__BackingField = value;
		}
	}

	public EffectTime DPDGBGHPPAO
	{
		[CompilerGenerated]
		get
		{
			return JPMDBMNHMOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPMDBMNHMOC__BackingField = value;
		}
	}

	public EffectTime PNMPNFJCAHC
	{
		[CompilerGenerated]
		get
		{
			return IIOHPFFOMFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIOHPFFOMFK__BackingField = value;
		}
	}

	public EffectTime ANGCDEJFKHP
	{
		[CompilerGenerated]
		get
		{
			return OEOJACGCIAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEOJACGCIAM__BackingField = value;
		}
	}

	public Transform AKAFGKCGJBK()
	{
		if (hitPoint != null)
		{
			return hitPoint;
		}
		return transform;
	}

	private void Awake()
	{
		if (leftAttackEffect != null)
		{
			GBLOFKPKJGM = leftAttackEffect.gameObject.AddComponent<EffectTime>();
			GBLOFKPKJGM.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (rightAttackEffect != null)
		{
			PNOFGIINEFJ = rightAttackEffect.gameObject.AddComponent<EffectTime>();
			PNOFGIINEFJ.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (leftSparkEffect != null)
		{
			BCIANJKCDLF = leftSparkEffect.gameObject.AddComponent<EffectTime>();
			BCIANJKCDLF.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (rightSparkEffect != null)
		{
			JODIJKILJOC = rightSparkEffect.gameObject.AddComponent<EffectTime>();
			JODIJKILJOC.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (straightExhaustEffect != null)
		{
			HHCJPOAMCNJ = straightExhaustEffect.gameObject.AddComponent<EffectTime>();
			HHCJPOAMCNJ.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (accelExhaustEffect != null)
		{
			DPDGBGHPPAO = accelExhaustEffect.gameObject.AddComponent<EffectTime>();
			DPDGBGHPPAO.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (decelTireFrictionEffect != null)
		{
			PNMPNFJCAHC = decelTireFrictionEffect.gameObject.AddComponent<EffectTime>();
			PNMPNFJCAHC.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (crashEffect != null)
		{
			ANGCDEJFKHP = crashEffect.gameObject.AddComponent<EffectTime>();
			ANGCDEJFKHP.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public CharacterBindInfo()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public Transform IJGEMIGBEFA()
	{
		if (itemAdsorbedPoint != null)
		{
			return itemAdsorbedPoint;
		}
		return transform;
	}
}
