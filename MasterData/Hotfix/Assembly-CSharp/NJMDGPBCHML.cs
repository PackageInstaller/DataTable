using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class NJMDGPBCHML : IALDMMBIMPE
{
	private TextureOverlay GMCOPCHOONG;

	protected override OEPPBAJLEHL ONINIDALKHL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void FMLOJIJGJJI(bool ECACABAAFDJ)
	{
		if (!(GMCOPCHOONG == null))
		{
			GMCOPCHOONG.active = ECACABAAFDJ;
		}
	}

	private void GMNDEBJANFP(DNJBEJGCEKM FJOHFBDLKDH)
	{
		EANDAENIPDI eANDAENIPDI = (EANDAENIPDI)FJOHFBDLKDH.PGLIFEADPLM;
		if (eANDAENIPDI != null)
		{
			FMLOJIJGJJI(eANDAENIPDI.IFFBMACOKKC);
		}
	}

	protected override void KMOJODPFGFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110013u, GMNDEBJANFP);
		FMLOJIJGJJI(ECACABAAFDJ: false);
	}

	protected override void DOOCCEOCFCO()
	{
		Volume component = NKKIJGDCLGA.NKAPEHMHMDB.GetComponent<Volume>();
		if (component == null || component.profile == null)
		{
			return;
		}
		foreach (VolumeComponent component2 in component.profile.components)
		{
			if (component2 is TextureOverlay gMCOPCHOONG)
			{
				GMCOPCHOONG = gMCOPCHOONG;
			}
			else
			{
				_ = component2 is MotionBlur;
			}
		}
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110013u, GMNDEBJANFP);
	}

	public NJMDGPBCHML(GameObject GHOGAOMOFMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 53;
		/*Error near IL_0004: Unknown opcode: 0xFC*/;
	}
}
