using CommonFrameWork;
using GF2.Message;
using Hocold;
using UnityEngine;

public class TipBoard : HocoldSceneObjBase
{
	public struct ACEDJNKDFHD
	{
		public int FGEANDDHBBM;

		public int BIEFEBJEBLA;

		public int FCMKJABEDAA;

		public bool OPJJKFGFAGB;
	}

	[Header("显示提示标题")]
	public int tipTitle = -1;

	[Header("显示标题按钮类型 1=跳跃 2=冲刺 3=反转")]
	public int tipTitleType = -1;

	[Header("显示提示内容(不填写就仅显示标题)")]
	public int tipContent = -1;

	[Header("显示提示位置")]
	public Transform tipPoint;

	private bool OPJJKFGFAGB;

	private ACEDJNKDFHD CBJNHMPKKCN;

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldShowTips, tipPoint, CBJNHMPKKCN);
	}

	private void NPKLPPAPLIH(GameObject PJIBLJBPEAO, bool OKNHELJJGAC)
	{
		if (PJIBLJBPEAO != null)
		{
			PJIBLJBPEAO.SetActive(OKNHELJJGAC);
		}
	}

	protected override void MHOBNMPGEOE()
	{
		base.MHOBNMPGEOE();
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldHideTips, null, null);
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		OPJJKFGFAGB = false;
		OPJJKFGFAGB = true;
		if (tipPoint == null && transform.childCount > 0)
		{
			tipPoint = transform.GetChild(0).transform;
		}
		CBJNHMPKKCN = default;
		CBJNHMPKKCN.FGEANDDHBBM = tipTitle;
		CBJNHMPKKCN.BIEFEBJEBLA = tipTitleType;
		CBJNHMPKKCN.FCMKJABEDAA = tipContent;
		CBJNHMPKKCN.OPJJKFGFAGB = OPJJKFGFAGB;
	}
}
