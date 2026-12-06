using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using LogEngine;
using UnityEngine;

public class OGIFCNEAKHI
{
	protected Object JOKHGFMKLHL;

	[CompilerGenerated]
	private int LKJCOPBFIMN__BackingField;

	[CompilerGenerated]
	private int FAPMGOMCMLO__BackingField;

	[CompilerGenerated]
	private int PNNLIHFAAEN__BackingField;

	[CompilerGenerated]
	private int BPGCGGANNEH__BackingField;

	private List<GameObject> MBCFKHJFHEI;

	public int AONBOMAEOHM
	{
		[CompilerGenerated]
		get
		{
			return LKJCOPBFIMN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LKJCOPBFIMN__BackingField = value;
		}
	}

	public int NPGHDHCADLC
	{
		[CompilerGenerated]
		get
		{
			return FAPMGOMCMLO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FAPMGOMCMLO__BackingField = value;
		}
	}

	public int IPECNGCHNGO
	{
		[CompilerGenerated]
		get
		{
			return PNNLIHFAAEN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PNNLIHFAAEN__BackingField = value;
		}
	}

	public int FEJKEEJAKIO
	{
		[CompilerGenerated]
		get
		{
			return BPGCGGANNEH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BPGCGGANNEH__BackingField = value;
		}
	}

	private void NIBNJCPNPBJ(Vector2Int AJHMFELMFFM, Vector2Int PPNKICEHMAO, Vector2Int OGAJLHKNJOB, Vector2Int GCPIBHIMNNP)
	{
		PEGPNHFNLMG(MBCFKHJFHEI.get_Item(0), AJHMFELMFFM, PPNKICEHMAO);
		PEGPNHFNLMG(MBCFKHJFHEI.get_Item(1), PPNKICEHMAO, OGAJLHKNJOB);
		PEGPNHFNLMG(MBCFKHJFHEI.get_Item(2), OGAJLHKNJOB, GCPIBHIMNNP);
		PEGPNHFNLMG(MBCFKHJFHEI.get_Item(3), GCPIBHIMNNP, AJHMFELMFFM);
	}

	public OGIFCNEAKHI(LIBKHDKBKHE CNDJMIHIFJM)
	{
		string text = null;
		switch (CNDJMIHIFJM)
		{
		case LIBKHDKBKHE.BattleRoom:
			text = "scene_darkzone/dz_roomedge_02";
			break;
		case LIBKHDKBKHE.PoisonGasRoom:
			text = "scene_darkzone/dz_roomedge_03";
			break;
		case LIBKHDKBKHE.BossRoom:
			text = "scene_darkzone/dz_roomedge_01";
			break;
		default:
			text = "Scene/Darkzone_Battle_Border";
			LoggerHelper.Error($"需求意外的房间特效显示,类型:{CNDJMIHIFJM}");
			break;
		}
		JOKHGFMKLHL = Singleton<JIHMNDGPNMF>.Instance.LCIHEEAFBCD(text);
		if (JOKHGFMKLHL == null)
		{
			LoggerHelper.Error($"没有加载到对应的地图边界特效，房间类型：{CNDJMIHIFJM}，资源路径：{text}");
			return;
		}
		MBCFKHJFHEI = new List<GameObject>();
		for (int i = 0; i < 4; i++)
		{
			GameObject gameObject = Object.Instantiate(JOKHGFMKLHL as GameObject, DarkGameRoot.Ins.OtherRoot.transform);
			gameObject.name = $"DarkRoomEffectBoundary({CNDJMIHIFJM.ToString()},{i})";
			gameObject.SetActive(value: false);
			MBCFKHJFHEI.Add(gameObject);
		}
	}

	public void GIHFCMGBOGI(int AONBOMAEOHM, int NPGHDHCADLC, int IPECNGCHNGO, int FEJKEEJAKIO)
	{
		if (MBCFKHJFHEI != null)
		{
			this.AONBOMAEOHM = AONBOMAEOHM;
			this.NPGHDHCADLC = NPGHDHCADLC;
			this.IPECNGCHNGO = IPECNGCHNGO;
			this.FEJKEEJAKIO = FEJKEEJAKIO;
			NIBNJCPNPBJ(new Vector2Int(AONBOMAEOHM, NPGHDHCADLC), new Vector2Int(IPECNGCHNGO, NPGHDHCADLC), new Vector2Int(IPECNGCHNGO, FEJKEEJAKIO), new Vector2Int(AONBOMAEOHM, FEJKEEJAKIO));
			for (int i = 0; i < MBCFKHJFHEI.Count; i++)
			{
				MBCFKHJFHEI.get_Item(i).SetActive(value: true);
			}
		}
	}

	public void EMLMMKOILKG()
	{
		if (MBCFKHJFHEI != null)
		{
			for (int i = 0; i < MBCFKHJFHEI.Count; i++)
			{
				MBCFKHJFHEI.get_Item(i).SetActive(value: false);
			}
		}
	}

	public void BGEOHDGJPOC()
	{
		if (MBCFKHJFHEI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JOKHGFMKLHL);
		}
	}

	private void PEGPNHFNLMG(GameObject PMMLMFADNNA, Vector2Int AAOPHNMCDBF, Vector2Int MLBGGGPCBLM)
	{
		if (MLBGGGPCBLM.x < AAOPHNMCDBF.x || MLBGGGPCBLM.y > AAOPHNMCDBF.y)
		{
			AAOPHNMCDBF += MLBGGGPCBLM;
			MLBGGGPCBLM = AAOPHNMCDBF - MLBGGGPCBLM;
			AAOPHNMCDBF -= MLBGGGPCBLM;
		}
		float num = IPDOOONLBFL.MHPACOAEGAP.AEGDKGKFIEC();
		Vector3 vector = new Vector3((float)AAOPHNMCDBF.x * num, 0f, (float)AAOPHNMCDBF.y * num);
		Vector3 vector2 = new Vector3((float)MLBGGGPCBLM.x * num, 0f, (float)MLBGGGPCBLM.y * num);
		PMMLMFADNNA.transform.position = (vector + vector2) * 0.5f;
		LineRenderer[] componentsInChildren = PMMLMFADNNA.GetComponentsInChildren<LineRenderer>();
		Vector3 vector3 = new Vector3(0f, 1.5f, 0f);
		Vector3 position = vector + vector3;
		Vector3 position2 = vector2 + vector3;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetPosition(0, position);
			componentsInChildren[i].SetPosition(1, position2);
		}
	}
}
