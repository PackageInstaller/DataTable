using System;
using CommonFrameWork;
using Spine;
using UnityEngine;

public class ACEOJOHPCLB
{
	public const string KKPLPJICCHI = "Assets/ConfigPrefab/SpinePrefab/Character/{0}/AutoGenerate_Scene.prefab";

	public string IJANCPEJPBA;

	public GameObject KPMGFHOHHOF;

	public Transform MAEFCAFLFGJ;

	public Action<ACEOJOHPCLB> LCJPHCHEHGO;

	private bool HGGGDMEEHAI = true;

	private Skin LNAJICGDHLB;

	private GFSpine ANKAOONOMAO;

	public Skeleton KNGLGBNKODF => ANKAOONOMAO.KNGLGBNKODF;

	public void MMLKGEJFGGL()
	{
		if (KPMGFHOHHOF != null)
		{
			LCJPHCHEHGO?.Invoke(this);
			return;
		}
		HGGGDMEEHAI = true;
		FNOAEGPOJKD.HDJBHLLKGNP(IJANCPEJPBA, KGNGHEFCHIO);
	}

	public void CIIPDBHGNNM(bool LNNJAJPDCIK)
	{
		if (LNNJAJPDCIK != HGGGDMEEHAI)
		{
			HGGGDMEEHAI = LNNJAJPDCIK;
			if (LNAJICGDHLB == null)
			{
				LNAJICGDHLB = new Skin("custom-skin");
			}
			LNAJICGDHLB.Clear();
			Skin skin = KNGLGBNKODF.Data.FindSkin(HGGGDMEEHAI ? "Open_Shadow" : "Close_Shadow");
			if (skin != null)
			{
				LNAJICGDHLB.AddSkin(skin);
			}
			Skin skin2 = KNGLGBNKODF.Data.FindSkin(IJANCPEJPBA);
			LNAJICGDHLB.AddSkin(skin2);
			KNGLGBNKODF.SetSkin(LNAJICGDHLB);
			KNGLGBNKODF.SetSlotsToSetupPose();
		}
	}

	public void GCOIBHGFMOC()
	{
		FNOAEGPOJKD.GCCMABMJBBD(KPMGFHOHHOF.gameObject);
	}

	private void KGNGHEFCHIO(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
			return;
		}
		KPMGFHOHHOF = BPNAMLNEDMJ as GameObject;
		if (KPMGFHOHHOF == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
			return;
		}
		if (MAEFCAFLFGJ == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KPMGFHOHHOF);
			Debug.LogError("加载" + LJOKKHADJFE + "失败,父节点不存在");
			return;
		}
		ANKAOONOMAO = KPMGFHOHHOF.GetComponent<GFSpine>();
		ANKAOONOMAO.PBEDHJLFBHF(IJANCPEJPBA);
		KPMGFHOHHOF.transform.SetParent(MAEFCAFLFGJ, worldPositionStays: false);
		LCJPHCHEHGO?.Invoke(this);
	}
}
