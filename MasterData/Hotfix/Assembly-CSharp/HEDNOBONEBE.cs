using System;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;

public class HEDNOBONEBE
{
	private Action<Button> FAPMMFAGJFE;

	private Button FLDBKDPCLNN;

	private KOOODOBOGBA.OFPKOLFGBEM NJFFDAIJCEJ;

	private NDLPBGGFIIO.HACJFDKDGEB CFNAKDKDMGJ;

	public HEDNOBONEBE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OKNKABDDDHJ()
	{
		FAPMMFAGJFE?.Invoke(FLDBKDPCLNN);
	}

	private Button HCBIAMPPENP(GameObject IEELGIJIDAL)
	{
		Button component = IEELGIJIDAL.GetComponent<Button>();
		if (component == null)
		{
			component = IEELGIJIDAL.transform.parent.GetComponent<Button>();
		}
		if (component == null && IEELGIJIDAL.name.ToLower().Equals("cast"))
		{
			component = IEELGIJIDAL.transform.parent.parent.GetComponent<Button>();
		}
		return component;
	}

	public void JNCNKBEBLFJ(Action<Button> JJKNCOLEFOO)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			FAPMMFAGJFE = JJKNCOLEFOO;
			NDLPBGGFIIO.DLPNNLPJHHF(CFNAKDKDMGJ, KOOODOBOGBA.OFPKOLFGBEM.Tutorial, OKNKABDDDHJ);
		}
	}

	public GameObject OJKNEBNAKBP(GameObject IEELGIJIDAL)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return IEELGIJIDAL;
		}
		FLDBKDPCLNN = HCBIAMPPENP(IEELGIJIDAL);
		if (FLDBKDPCLNN == null)
		{
			return IEELGIJIDAL;
		}
		NDLPBGGFIIO.HACJFDKDGEB hACJFDKDGEB = NDLPBGGFIIO.PCKFKKCJPEA(FLDBKDPCLNN.transform);
		if (hACJFDKDGEB == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return IEELGIJIDAL;
		}
		CFNAKDKDMGJ = hACJFDKDGEB;
		NDLPBGGFIIO.BGPEAPFFLBI(FLDBKDPCLNN.transform);
		if (UIElementSwitch.showPlatformHook.TryGetValue(FLDBKDPCLNN.gameObject, out var value))
		{
			Component component = value.DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
			if (component != null)
			{
				return component.gameObject;
			}
		}
		return IEELGIJIDAL;
	}

	public void JNCNKBEBLFJ(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, Action<Button> JJKNCOLEFOO)
	{
		FAPMMFAGJFE = JJKNCOLEFOO;
		CFNAKDKDMGJ = CJDMLLCOCGH;
		NDLPBGGFIIO.DLPNNLPJHHF(CFNAKDKDMGJ, KOOODOBOGBA.OFPKOLFGBEM.Tutorial, OKNKABDDDHJ);
	}

	public void JEJJNDHLGHB(bool AOPILABDJKP, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		NJFFDAIJCEJ = NCIOMIIICEK;
	}

	public void GCOIBHGFMOC()
	{
		LOIAIOPNAIB();
		CFNAKDKDMGJ = NDLPBGGFIIO.HACJFDKDGEB.None;
	}

	public void LOIAIOPNAIB()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			NDLPBGGFIIO.KJKKLBOHBPB(OKNKABDDDHJ);
			FAPMMFAGJFE = null;
		}
	}
}
