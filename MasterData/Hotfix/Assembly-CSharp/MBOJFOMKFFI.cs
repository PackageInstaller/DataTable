using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBOJFOMKFFI
{
	private static readonly int GHOFEBNDNEJ = Animator.StringToHash("Bool");

	private int JFDBEBMJNEE;

	private Action<int> ECDIPPEGKPA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton COGODCCAHMB;

	private Animator BNLLNCFPJGM;

	private Text DCLHIBHKHKB;

	private void OLMINFAOGAC(GameObject PJIBLJBPEAO)
	{
		ECDIPPEGKPA?.Invoke(JFDBEBMJNEE);
	}

	public MBOJFOMKFFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(COGODCCAHMB).onClick = OLMINFAOGAC;
	}

	public void OBELMAJNHHK(Action<int> JJKNCOLEFOO)
	{
		ECDIPPEGKPA = JJKNCOLEFOO;
	}

	public void BHGGDOCCCPF(bool DCNCKLOKFJM)
	{
		BNLLNCFPJGM.SetBool(GHOFEBNDNEJ, DCNCKLOKFJM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		BNLLNCFPJGM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Switch");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void NLIODEOLIOF(int JFDBEBMJNEE, string FCMKJABEDAA)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		DCLHIBHKHKB.text = FCMKJABEDAA;
	}
}
