using System.Collections.Generic;
using System.Xml;
using Battle.LevelTrigger;
using UnityEngine;

public class LTEBattleGuide : LevelTriggerEventBase
{
	public enum MAJKLBKDKEE
	{
		eText,
		eCounter,
		eArea,
		eObject,
		eUI
	}

	public int mSwitchType;

	public MAJKLBKDKEE mGuideType;

	public int mStepId;

	public int mHintId;

	public int mUIStayTime;

	public bool mRepeatLimit;

	public int mTextType;

	public int mCounterId;

	public int mAreaNum = 1;

	public LTBStayArea[] mAreaScript = new LTBStayArea[0];

	public bool mCameraAnim;

	public int mObjectNum = 1;

	public LTEChangeObjectTag[] mObjectArray = new LTEChangeObjectTag[0];

	public bool IsRepeated;

	private Dictionary<int, LTBStayArea> JPAIABMHFHH()
	{
		Dictionary<int, LTBStayArea> dictionary = new Dictionary<int, LTBStayArea>();
		LTBStayArea[] componentsInChildren = GameObject.Find("TriggerRoot").GetComponentsInChildren<LTBStayArea>();
		foreach (LTBStayArea lTBStayArea in componentsInChildren)
		{
			dictionary.set_Item(lTBStayArea.triggerId, lTBStayArea);
		}
		return dictionary;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		mEventData = new ABGBPOFKNJA();
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eBattleGuide;
		mSwitchType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "switch_type");
		mGuideType = (MAJKLBKDKEE)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "guide_type");
		mStepId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "step_id");
		mTextType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "text_type");
		mCounterId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "counter_id");
		mCameraAnim = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "camera_anim");
		IsRepeated = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_repeated");
		int[] array = CICBDNJLIBA.KPHHGDBFBEB(JJFCCPGGFEN.GetAttribute("area_params"));
		Dictionary<int, LTBStayArea> dictionary = JPAIABMHFHH();
		List<LTBStayArea> list = new List<LTBStayArea>();
		int[] array2 = array;
		foreach (int key in array2)
		{
			if (dictionary.ContainsKey(key))
			{
				list.Add(dictionary.get_Item(key));
			}
		}
		mAreaScript = list.ToArray();
		mAreaNum = mAreaScript.Length;
		uint[] array3 = CICBDNJLIBA.NFIPLDJNMIJ(JJFCCPGGFEN.GetAttribute("object_params"));
		Dictionary<uint, LTEChangeObjectTag> dictionary2 = MMDFPFFPNLA();
		List<LTEChangeObjectTag> list2 = new List<LTEChangeObjectTag>();
		uint[] array4 = array3;
		foreach (uint key2 in array4)
		{
			if (dictionary2.ContainsKey(key2))
			{
				list2.Add(dictionary2.get_Item(key2));
			}
		}
		mObjectArray = list2.ToArray();
		mObjectNum = mObjectArray.Length;
		mHintId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "hint_id");
		mUIStayTime = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "ui_staytime");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private Dictionary<uint, LTEChangeObjectTag> MMDFPFFPNLA()
	{
		Dictionary<uint, LTEChangeObjectTag> dictionary = new Dictionary<uint, LTEChangeObjectTag>();
		LTEChangeObjectTag[] componentsInChildren = GameObject.Find("_ObstacleRoot").GetComponentsInChildren<LTEChangeObjectTag>(includeInactive: true);
		foreach (LTEChangeObjectTag lTEChangeObjectTag in componentsInChildren)
		{
			dictionary.set_Item(lTEChangeObjectTag.guid, lTEChangeObjectTag);
		}
		componentsInChildren = GameObject.Find("_Environment").GetComponentsInChildren<LTEChangeObjectTag>(includeInactive: true);
		foreach (LTEChangeObjectTag lTEChangeObjectTag2 in componentsInChildren)
		{
			dictionary.set_Item(lTEChangeObjectTag2.guid, lTEChangeObjectTag2);
		}
		return dictionary;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 28.ToString());
		PLDPOFHAAMB.SetAttribute("switch_type", mSwitchType.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int num = (int)mGuideType;
		pLDPOFHAAMB.SetAttribute("guide_type", num.ToString());
		PLDPOFHAAMB.SetAttribute("step_id", mStepId.ToString());
		PLDPOFHAAMB.SetAttribute("repeat_limit", mRepeatLimit.ToString());
		PLDPOFHAAMB.SetAttribute("text_type", mTextType.ToString());
		PLDPOFHAAMB.SetAttribute("counter_id", mCounterId.ToString());
		PLDPOFHAAMB.SetAttribute("camera_anim", mCameraAnim.ToString());
		PLDPOFHAAMB.SetAttribute("is_repeated", IsRepeated.ToString());
		PLDPOFHAAMB.SetAttribute("hint_id", mHintId.ToString());
		PLDPOFHAAMB.SetAttribute("ui_staytime", mUIStayTime.ToString());
		if (mGuideType != MAJKLBKDKEE.eArea)
		{
			mAreaScript = new LTBStayArea[0];
		}
		if (mGuideType != MAJKLBKDKEE.eObject)
		{
			mObjectArray = new LTEChangeObjectTag[0];
		}
		string text = GONLJCGAHJI();
		if (text == null)
		{
			return false;
		}
		string text2 = CHMHHONMIDC();
		if (text2 == null)
		{
			return false;
		}
		PLDPOFHAAMB.SetAttribute("area_params", text);
		PLDPOFHAAMB.SetAttribute("object_params", text2);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	private string GONLJCGAHJI()
	{
		string text = string.Empty;
		LTBStayArea[] array = mAreaScript;
		foreach (LTBStayArea lTBStayArea in array)
		{
			if (lTBStayArea != null)
			{
				if (lTBStayArea.triggerId == 0)
				{
					Debug.LogError("引导开启关闭事件的【区域指引】，区域必须在事件之前！");
					return null;
				}
				text = text + lTBStayArea.triggerId + ",";
			}
		}
		return text.TrimEnd(',');
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 21;
		string text = $"{mSwitchType}|{(int)mGuideType}|{mStepId}|{mTextType}|{mCounterId}|{(mCameraAnim ? 1 : 0)}";
		text = text + "|" + CHMHHONMIDC();
		text += "|";
		LTBStayArea[] array = mAreaScript;
		foreach (LTBStayArea lTBStayArea in array)
		{
			if (lTBStayArea != null)
			{
				text = text + lTBStayArea.KNMDCDIPGLN() + ",";
			}
		}
		text = text.TrimEnd(',');
		text += $"|{(IsRepeated ? 1 : 0)}";
		text += $"|{mHintId}|{mUIStayTime}";
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eBattleGuide;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private string CHMHHONMIDC()
	{
		string text = string.Empty;
		LTEChangeObjectTag[] array = mObjectArray;
		foreach (LTEChangeObjectTag lTEChangeObjectTag in array)
		{
			if (lTEChangeObjectTag != null)
			{
				if (lTEChangeObjectTag.guid == 0)
				{
					Debug.LogError("引导开启关闭事件的【物体指引】，当前物体挂载的LTEChangeObjectTag没有初始化！");
					return null;
				}
				text = text + lTEChangeObjectTag.guid + ",";
			}
		}
		return text.TrimEnd(',');
	}
}
