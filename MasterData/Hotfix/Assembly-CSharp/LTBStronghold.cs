using System.Collections.Generic;
using System.Xml;
using UnityEngine;

[ExecuteAlways]
public class LTBStronghold : LevelTriggerBase
{
	[SerializeField]
	public int sideOP;

	[SerializeField]
	public bool bImmediateTriggerIfDead;

	public Vector2[] mAreaPoints2D;

	private BoxCollider EFNHEIIICFF;

	public int StrongholdId;

	public int OldStrongholdID;

	[SerializeField]
	public bool IsChangeBySideRoleNum;

	public static HashSet<int> s_LTBStrongHoldIDs = new HashSet<int>();

	public int IKADDHKNMJC
	{
		get
		{
			return sideOP switch
			{
				0 => 1, 
				1 => 2, 
				2 => 4, 
				_ => 1, 
			};
		}
		set
		{
			switch ((StageSide)value)
			{
			case StageSide.Player1:
				sideOP = 0;
				break;
			case StageSide.Player2:
				sideOP = 1;
				break;
			case StageSide.Player3:
				sideOP = 2;
				break;
			default:
				sideOP = 0;
				break;
			}
		}
	}

	private string OCHDDDGCELJ
	{
		get
		{
			string text = string.Empty;
			List<uint> list = LLDKCAAJPLP.GPDHHEIFGED(mAreaPoints2D);
			if (list.Count >= 1)
			{
				text += list.get_Item(0);
			}
			for (int i = 1; i < list.Count; i++)
			{
				text = text + "," + list.get_Item(i);
			}
			return text;
		}
	}

	public static int LNGHMPPLHOB()
	{
		for (int i = 1; i < int.MaxValue; i++)
		{
			if (!s_LTBStrongHoldIDs.Contains(i))
			{
				s_LTBStrongHoldIDs.Add(i);
				return i;
			}
		}
		return 0;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		IKADDHKNMJC = DMLAAAJAFLL.APNBAMFPDLO;
		bImmediateTriggerIfDead = DMLAAAJAFLL.DGKOOMLKBJA;
		IsChangeBySideRoleNum = DMLAAAJAFLL.MJHJDECAOOA;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < DMLAAAJAFLL.MLIBANDIOIP.Count; i++)
		{
			Vector3 vector = DMLAAAJAFLL.MLIBANDIOIP.get_Item(i);
			list.Add(new Vector2(vector.x, vector.z));
		}
		mAreaPoints2D = list.ToArray();
		Transform transform = base.transform.Find("区域");
		if (transform != null)
		{
			EFNHEIIICFF = transform.GetComponent<BoxCollider>();
			if (EFNHEIIICFF != null && list.Count == 4)
			{
				float magnitude = (list.get_Item(3) - list.get_Item(0)).magnitude;
				float magnitude2 = (list.get_Item(1) - list.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector2 = (list.get_Item(0) + list.get_Item(1) + list.get_Item(2) + list.get_Item(3)) / 4f;
				EFNHEIIICFF.transform.position = new Vector3(vector2.x, 0.1f, vector2.y);
				EFNHEIIICFF.size = size;
			}
		}
		transform.Rotate(new Vector3(0f, DMLAAAJAFLL.NIINKNEDNMP, 0f));
		OldStrongholdID = LLDKCAAJPLP.IDCIJIGJIFH;
		LLDKCAAJPLP.IDCIJIGJIFH++;
		StrongholdId = (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("stronghold_id") ? int.Parse(DMLAAAJAFLL.COOMKONAJKP.GetAttribute("stronghold_id")) : 0);
		if (StrongholdId == 0)
		{
			StrongholdId = LNGHMPPLHOB();
		}
		s_LTBStrongHoldIDs.Add(StrongholdId);
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		int num = 9;
		if (bImmediateTriggerIfDead)
		{
			num = 10;
		}
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		JJFCCPGGFEN.SetAttribute("args", IHCHOJFOAAJ + "|" + LLDKCAAJPLP.MGPPPEJGOOK(NABCKELIEKA()) + "|" + IsChangeBySideRoleNum);
		return true;
	}

	private void Awake()
	{
		if (!Application.IsPlaying(gameObject))
		{
			StrongholdId = LNGHMPPLHOB();
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		mAreaPoints2D = EOOFPGNPJEF();
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 4.ToString());
		JJFCCPGGFEN.SetAttribute("init_side", IKADDHKNMJC.ToString());
		JJFCCPGGFEN.SetAttribute("immediate", bImmediateTriggerIfDead.ToString());
		JJFCCPGGFEN.SetAttribute("stronghold_id", StrongholdId.ToString());
		JJFCCPGGFEN.SetAttribute("IsChangeBySideRoleNum", IsChangeBySideRoleNum.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = base.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		xmlElement.SetAttribute("id", IHCHOJFOAAJ.ToString());
		xmlElement.SetAttribute("init_side", IKADDHKNMJC.ToString());
		xmlElement.SetAttribute("points", OCHDDDGCELJ);
		JJFCCPGGFEN.AppendChild(xmlElement);
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
	}
}
