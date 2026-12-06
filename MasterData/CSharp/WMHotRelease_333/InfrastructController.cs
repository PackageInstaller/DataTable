using System.Collections.Generic;

public class InfrastructController
{
	private static InfrastructController _inst;

	public static Dictionary<PlatformType, string> _unlockIndexDic = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			"control_level"
		},
		{
			PlatformType.Mining,
			"mining_max_lv"
		},
		{
			PlatformType.Power,
			"power_max_lv"
		},
		{
			PlatformType.Dormitory,
			"dormitory_max_lv"
		},
		{
			PlatformType.Refinery,
			"refinery_max_lv"
		},
		{
			PlatformType.Transport,
			"transport_max_lv"
		}
	};

	public Dictionary<PlatformType, string> platFormNames = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			WMClientLanguage.GetString("Key904")
		},
		{
			PlatformType.Mining,
			WMClientLanguage.GetString("Key908")
		},
		{
			PlatformType.Power,
			WMClientLanguage.GetString("Key909")
		},
		{
			PlatformType.Rest,
			WMClientLanguage.GetString("Key906")
		},
		{
			PlatformType.Dormitory,
			WMClientLanguage.GetString("Key906")
		},
		{
			PlatformType.Refinery,
			WMClientLanguage.GetString("Key1078")
		},
		{
			PlatformType.Transport,
			WMClientLanguage.GetString("Key1249")
		}
	};

	public Dictionary<PlatformType, string> platformEffect1 = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			string.Empty
		},
		{
			PlatformType.Mining,
			WMClientLanguage.GetString("Key967")
		},
		{
			PlatformType.Power,
			WMClientLanguage.GetString("Key1079")
		},
		{
			PlatformType.Dormitory,
			WMClientLanguage.GetString("Key2178")
		},
		{
			PlatformType.Refinery,
			WMClientLanguage.GetString("Key1102")
		},
		{
			PlatformType.Transport,
			WMClientLanguage.GetString("Key1156")
		}
	};

	public Dictionary<PlatformType, string> platformEffect2 = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			string.Empty
		},
		{
			PlatformType.Mining,
			WMClientLanguage.GetString("Key969")
		},
		{
			PlatformType.Power,
			WMClientLanguage.GetString("Key1423")
		},
		{
			PlatformType.Dormitory,
			WMClientLanguage.GetString("Key1096")
		},
		{
			PlatformType.Refinery,
			string.Empty
		},
		{
			PlatformType.Transport,
			WMClientLanguage.GetString("Key1157")
		}
	};

	public Dictionary<PlatformType, string> platformEnglishName = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			"CONTROL PLATFORM"
		},
		{
			PlatformType.Mining,
			"MINING PLATFORM"
		},
		{
			PlatformType.Power,
			"POWER PLATFORM"
		},
		{
			PlatformType.Dormitory,
			"RESIDENT PLATFORM"
		},
		{
			PlatformType.Refinery,
			"REFINING PLATFORM"
		},
		{
			PlatformType.Transport,
			"TRANSPORT PLATFORM"
		}
	};

	public Dictionary<PlatformType, string> platformLogoName = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Transport,
			"ui-jj-yspt-dtb"
		},
		{
			PlatformType.Refinery,
			"ui-jj-jlpt-dtb"
		}
	};

	public InfrastructDataModel infrastructDataModel { get; private set; }

	public static InfrastructController Inst => _inst ?? (_inst = new InfrastructController());

	public void Startup(Dictionary<string, object> platformObjDic)
	{
		Dictionary<string, object> infrastructureInfoObj = platformObjDic.get_Item("infrastructureInfo") as Dictionary<string, object>;
		infrastructDataModel = new InfrastructDataModel();
		infrastructDataModel.Init(infrastructureInfoObj);
	}

	public Dictionary<PlatformType, PlatformBaseData> GetAllPlatformDic()
	{
		return infrastructDataModel.platformInfoDict;
	}

	public PlatformBaseData GetPlatformData(PlatformType platformType)
	{
		return infrastructDataModel.platformInfoDict.get_Item(platformType);
	}

	public Dictionary<int, PlatformDutyPosInfo> GetPlatformDutyInfo(PlatformType platformType, bool isChild, int childId = -1)
	{
		PlatformBaseData platformData = GetPlatformData(platformType);
		if (isChild)
		{
			return platformData.ChildDataDic.get_Item(childId).DutyPosInfos;
		}
		return platformData.DutyPosInfo;
	}

	public bool DormitoryCardCanAdd()
	{
		long serverTime = RpcClient.inst.ServerTime;
		int num = int.Parse(GetPlatformData(PlatformType.Dormitory).PlatformConfig.get_Item("recover_time")) * 60;
		foreach (KeyValuePair<int, long> item in infrastructDataModel.dormitoryStartTimeDict)
		{
			if (item.Value + num < serverTime)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanGetInfrastruct()
	{
		if (DormitoryCardCanAdd())
		{
			return true;
		}
		foreach (KeyValuePair<PlatformType, PlatformBaseData> item in infrastructDataModel.platformInfoDict)
		{
			PlatformBaseData value = item.Value;
			if (value.ChildDataDic == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, PlatformChildData> item2 in value.ChildDataDic)
			{
				if (item2.Value.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Clear()
	{
		infrastructDataModel = null;
	}
}
