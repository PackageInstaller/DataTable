using System.Runtime.CompilerServices;
using UnityEngine;

namespace MiniGames.Bicycle;

public class CharacterBindInfo : MonoBehaviour
{
	[Header("左侧碰撞特效")]
	public Transform leftSparkEffect;

	[Header("右侧碰撞特效")]
	public Transform rightSparkEffect;

	[CompilerGenerated]
	private EffectTime EHDCABIAMGJ__BackingField;

	[CompilerGenerated]
	private EffectTime DLKEHIGPELG__BackingField;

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

	private void Awake()
	{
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
	}
}
