using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEOPJOLBPGC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image BPONGNCGKKB;

	public void CLEAMLFENID(Color DEMILDDLMBN)
	{
		BPONGNCGKKB.color = DEMILDDLMBN;
	}

	public void MHEEICBDOEE()
	{
	}

	public LEOPJOLBPGC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GJJFNPMNKGG(NECKPKCEBJM: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BPONGNCGKKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Banner");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GJJFNPMNKGG(bool NECKPKCEBJM)
	{
		BPONGNCGKKB.gameObject.JMHGAPHAOEO(NECKPKCEBJM);
	}
}
