using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHAPCBNJHDJ
{
	private Action<int> JJKNCOLEFOO;

	public int NPIKBOHEJED;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private Text ALECGJNLLNK;

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		HBIKALEDCHO.interactable = !AEGBDPPNNHC;
	}

	public LHAPCBNJHDJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JJKNCOLEFOO?.Invoke(NPIKBOHEJED);
		};
	}

	public void PKBKGFGNFBL(int NPIKBOHEJED, Action<int> JJKNCOLEFOO)
	{
		this.NPIKBOHEJED = NPIKBOHEJED;
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		ALECGJNLLNK.text = (NPIKBOHEJED + 1).ToString();
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		JJKNCOLEFOO?.Invoke(NPIKBOHEJED);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
