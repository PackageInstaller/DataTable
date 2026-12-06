using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;

public class LTBEnterArea : LevelTriggerBase
{
	public Vector2[] mAreaPoints2D;

	public bool bTriggerOnStay;

	[CompilerGenerated]
	private bool JOOIDCMBNCL__BackingField;

	[CompilerGenerated]
	private bool FBJKELOOMNC__BackingField = true;

	private BoxCollider EFNHEIIICFF;

	public bool JBJOOJNHNKP
	{
		[CompilerGenerated]
		get
		{
			return JOOIDCMBNCL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOOIDCMBNCL__BackingField = value;
		}
	}

	public bool DNJKLLEIAKP
	{
		[CompilerGenerated]
		get
		{
			return FBJKELOOMNC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FBJKELOOMNC__BackingField = value;
		}
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", (JBJOOJNHNKP ? 4 : 5).ToString());
		string value = "1,2,3,4";
		if (JBJOOJNHNKP)
		{
			JJFCCPGGFEN.SetAttribute("args", LLDKCAAJPLP.HADAHIHGHJG(NABCKELIEKA()));
		}
		else
		{
			JJFCCPGGFEN.SetAttribute("args", value);
		}
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < DMLAAAJAFLL.MLIBANDIOIP.Count; i++)
		{
			Vector3 vector = DMLAAAJAFLL.MLIBANDIOIP.get_Item(i);
			list.Add(new Vector2(vector.x, vector.z));
		}
		mAreaPoints2D = list.ToArray();
		JBJOOJNHNKP = DMLAAAJAFLL.NGIAFGHGPOH;
		DNJKLLEIAKP = DMLAAAJAFLL.KHMAJECBPDP;
		bTriggerOnStay = DMLAAAJAFLL.KAIIDMGJBJC;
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
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		bool result = true;
		mAreaPoints2D = EOOFPGNPJEF();
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 1.ToString());
		JJFCCPGGFEN.SetAttribute("friend_trigger", DNJKLLEIAKP.ToString());
		JJFCCPGGFEN.SetAttribute("enemy_trigger", JBJOOJNHNKP.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_on_stay", bTriggerOnStay.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = base.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		JJFCCPGGFEN.AppendChild(xmlElement);
		if (JBJOOJNHNKP)
		{
			if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN))
			{
				result = false;
			}
		}
		else if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true))
		{
			result = false;
		}
		return result;
	}
}
