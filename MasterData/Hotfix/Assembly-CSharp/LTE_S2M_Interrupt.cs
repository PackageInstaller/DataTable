using System.Xml;
using UnityEngine;

public class LTE_S2M_Interrupt : LevelTriggerEventBase
{
	public int TriggerId;

	[HideInInspector]
	public int Init_TriggerId;

	[HideInInspector]
	public int[] EventIDs;

	[HideInInspector]
	public int Init_EventId;

	[HideInInspector]
	public int[] Init_EventIds;

	public bool ForceFinish;

	public LevelTriggerBase _triggerBase;

	public LevelTriggerEventBase _eventBase;

	public LevelTriggerEventBase[] _eventsBase;

	private string DEIMHNLFKLD;

	private string[] HCCAMLDEGLD;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 71.ToString());
		string text = ((_triggerBase != null) ? _triggerBase.NKADKGAMLLJ.ToString() : "0");
		text = text + "|" + ((_eventBase != null) ? CEOFKEBLKDP(_eventBase.NGLEMGIDJMF) : 0);
		string text2 = "";
		if (_eventsBase != null && _eventsBase.Length != 0)
		{
			for (int i = 0; i < _eventsBase.Length; i++)
			{
				LevelTriggerEventBase levelTriggerEventBase = _eventsBase[i];
				text2 += ((levelTriggerEventBase != null) ? CEOFKEBLKDP(levelTriggerEventBase.NGLEMGIDJMF) : 0);
				if (i < _eventsBase.Length - 1)
				{
					text2 += ",";
				}
			}
		}
		text = text + "|" + ForceFinish;
		text = text + "|" + text2;
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	private void JMNKKCJFGBM()
	{
		if (!string.IsNullOrEmpty(DEIMHNLFKLD))
		{
			if (_eventBase == null)
			{
				LevelTriggerEventBase[] array = Object.FindObjectsOfType<LevelTriggerEventBase>();
				foreach (LevelTriggerEventBase levelTriggerEventBase in array)
				{
					if (levelTriggerEventBase.UniqueId == DEIMHNLFKLD)
					{
						_eventBase = levelTriggerEventBase;
						break;
					}
				}
			}
		}
		else if (_eventBase == null)
		{
			LevelTriggerEventBase[] array = Object.FindObjectsOfType<LevelTriggerEventBase>();
			foreach (LevelTriggerEventBase levelTriggerEventBase2 in array)
			{
				if (levelTriggerEventBase2.NGLEMGIDJMF == Init_EventId)
				{
					_eventBase = levelTriggerEventBase2;
					break;
				}
			}
		}
		if (HCCAMLDEGLD != null)
		{
			_eventsBase = new LevelTriggerEventBase[HCCAMLDEGLD.Length];
			LevelTriggerEventBase[] array2 = Object.FindObjectsOfType<LevelTriggerEventBase>();
			for (int j = 0; j < _eventsBase.Length; j++)
			{
				LevelTriggerEventBase[] array = array2;
				foreach (LevelTriggerEventBase levelTriggerEventBase3 in array)
				{
					if (levelTriggerEventBase3.UniqueId == HCCAMLDEGLD[j])
					{
						_eventsBase[j] = levelTriggerEventBase3;
						break;
					}
				}
			}
			return;
		}
		_eventsBase = new LevelTriggerEventBase[Init_EventIds.Length];
		LevelTriggerEventBase[] array3 = Object.FindObjectsOfType<LevelTriggerEventBase>();
		for (int k = 0; k < _eventsBase.Length; k++)
		{
			LevelTriggerEventBase[] array = array3;
			foreach (LevelTriggerEventBase levelTriggerEventBase4 in array)
			{
				if (levelTriggerEventBase4.NGLEMGIDJMF == Init_EventIds[k])
				{
					_eventsBase[k] = levelTriggerEventBase4;
					break;
				}
			}
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 74.ToString());
		PLDPOFHAAMB.SetAttribute("interrupt_trigger_id", TriggerId.ToString());
		PLDPOFHAAMB.SetAttribute("interrupt_event_id", (_eventBase != null) ? CEOFKEBLKDP(_eventBase.NGLEMGIDJMF).ToString() : "0");
		if (_eventBase != null && !string.IsNullOrEmpty(_eventBase.UniqueId))
		{
			PLDPOFHAAMB.SetAttribute("bind_unique_event", _eventBase.UniqueId);
		}
		string text = "";
		string text2 = "";
		if (_eventsBase != null && _eventsBase.Length != 0)
		{
			for (int i = 0; i < _eventsBase.Length; i++)
			{
				LevelTriggerEventBase levelTriggerEventBase = _eventsBase[i];
				text += ((levelTriggerEventBase != null) ? CEOFKEBLKDP(levelTriggerEventBase.NGLEMGIDJMF) : 0);
				text2 += ((levelTriggerEventBase != null) ? levelTriggerEventBase.UniqueId : "");
				if (i < _eventsBase.Length - 1)
				{
					text += ",";
					text2 += ",";
				}
			}
		}
		PLDPOFHAAMB.SetAttribute("interrupt_event_ids", text);
		if (!string.IsNullOrEmpty(text2))
		{
			PLDPOFHAAMB.SetAttribute("bind_unique_events", text2);
		}
		PLDPOFHAAMB.SetAttribute("force_finish", ForceFinish.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eInterruptGuildwar;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (JJFCCPGGFEN.HasAttribute("bind_unique_event"))
		{
			DEIMHNLFKLD = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "bind_unique_event");
		}
		if (JJFCCPGGFEN.HasAttribute("bind_unique_events"))
		{
			string text = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "bind_unique_events");
			HCCAMLDEGLD = text.Split(',');
		}
		TriggerId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "interrupt_trigger_id");
		Init_TriggerId = TriggerId;
		EventIDs = BKMHGHJGIKD.KOPKGNPDPIH(JJFCCPGGFEN, "interrupt_event_ids");
		Init_EventIds = EventIDs;
		Init_EventId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "interrupt_event_id");
		ForceFinish = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "force_finish");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private static int CEOFKEBLKDP(int EBIKBKEKOHI)
	{
		if (EBIKBKEKOHI <= 0)
		{
			return EBIKBKEKOHI;
		}
		int oPALACLJDIA = (int)LLDKCAAJPLP.OPALACLJDIA;
		if (EBIKBKEKOHI / 1000 == oPALACLJDIA)
		{
			return EBIKBKEKOHI;
		}
		return oPALACLJDIA * 1000 + EBIKBKEKOHI % 1000;
	}

	public override void MBAAKFBMNON()
	{
		base.MBAAKFBMNON();
		JMNKKCJFGBM();
	}
}
