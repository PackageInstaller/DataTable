using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetHandbookInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__petId;

	private uint? __pbn__lv;

	private uint? __pbn__exp;

	private bool? __pbn__had;

	private uint? __pbn__rewardedLv;

	private uint? __pbn__reportRewardTimes;

	private uint? __pbn__selectedColorful;

	private uint? __pbn__surveyCount;

	private uint? __pbn__obtainCount;

	private uint? __pbn__source;

	[ProtoMember(1, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(2, Name = "tasks")]
	public List<PetHandbookInvestigate> tasks { get; } = new List<PetHandbookInvestigate>();

	[ProtoMember(3, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(4, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(5, Name = "colors")]
	public uint[] colors { get; set; }

	[ProtoMember(6, Name = "had")]
	public bool had
	{
		get
		{
			return __pbn__had == true;
		}
		set
		{
			__pbn__had = value;
		}
	}

	[ProtoMember(7, Name = "rewarded_lv")]
	public uint rewardedLv
	{
		get
		{
			return __pbn__rewardedLv.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardedLv = value;
		}
	}

	[ProtoMember(8, Name = "colorfuls")]
	public uint[] colorfuls { get; set; }

	[ProtoMember(9, Name = "report_reward_times")]
	public uint reportRewardTimes
	{
		get
		{
			return __pbn__reportRewardTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__reportRewardTimes = value;
		}
	}

	[ProtoMember(10, Name = "selected_colorful")]
	public uint selectedColorful
	{
		get
		{
			return __pbn__selectedColorful.GetValueOrDefault();
		}
		set
		{
			__pbn__selectedColorful = value;
		}
	}

	[ProtoMember(11, Name = "survey_count")]
	public uint surveyCount
	{
		get
		{
			return __pbn__surveyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__surveyCount = value;
		}
	}

	[ProtoMember(12, Name = "obtain_count")]
	public uint obtainCount
	{
		get
		{
			return __pbn__obtainCount.GetValueOrDefault();
		}
		set
		{
			__pbn__obtainCount = value;
		}
	}

	[ProtoMember(13, Name = "source")]
	public uint source
	{
		get
		{
			return __pbn__source.GetValueOrDefault();
		}
		set
		{
			__pbn__source = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetHad(bool had)
	{
		if (!ProtoPoolBase.CheckDefault(had))
		{
			this.had = had;
		}
	}

	public bool ShouldSerializeHad()
	{
		return __pbn__had.HasValue;
	}

	public void ResetHad()
	{
		__pbn__had = null;
	}

	public void SetRewardedLv(uint rewardedLv)
	{
		if (!ProtoPoolBase.CheckDefault(rewardedLv))
		{
			this.rewardedLv = rewardedLv;
		}
	}

	public bool ShouldSerializeRewardedLv()
	{
		return __pbn__rewardedLv.HasValue;
	}

	public void ResetRewardedLv()
	{
		__pbn__rewardedLv = null;
	}

	public void SetReportRewardTimes(uint reportRewardTimes)
	{
		if (!ProtoPoolBase.CheckDefault(reportRewardTimes))
		{
			this.reportRewardTimes = reportRewardTimes;
		}
	}

	public bool ShouldSerializeReportRewardTimes()
	{
		return __pbn__reportRewardTimes.HasValue;
	}

	public void ResetReportRewardTimes()
	{
		__pbn__reportRewardTimes = null;
	}

	public void SetSelectedColorful(uint selectedColorful)
	{
		if (!ProtoPoolBase.CheckDefault(selectedColorful))
		{
			this.selectedColorful = selectedColorful;
		}
	}

	public bool ShouldSerializeSelectedColorful()
	{
		return __pbn__selectedColorful.HasValue;
	}

	public void ResetSelectedColorful()
	{
		__pbn__selectedColorful = null;
	}

	public void SetSurveyCount(uint surveyCount)
	{
		if (!ProtoPoolBase.CheckDefault(surveyCount))
		{
			this.surveyCount = surveyCount;
		}
	}

	public bool ShouldSerializeSurveyCount()
	{
		return __pbn__surveyCount.HasValue;
	}

	public void ResetSurveyCount()
	{
		__pbn__surveyCount = null;
	}

	public void SetObtainCount(uint obtainCount)
	{
		if (!ProtoPoolBase.CheckDefault(obtainCount))
		{
			this.obtainCount = obtainCount;
		}
	}

	public bool ShouldSerializeObtainCount()
	{
		return __pbn__obtainCount.HasValue;
	}

	public void ResetObtainCount()
	{
		__pbn__obtainCount = null;
	}

	public void SetSource(uint source)
	{
		if (!ProtoPoolBase.CheckDefault(source))
		{
			this.source = source;
		}
	}

	public bool ShouldSerializeSource()
	{
		return __pbn__source.HasValue;
	}

	public void ResetSource()
	{
		__pbn__source = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetId();
		foreach (PetHandbookInvestigate task in tasks)
		{
			if (task != null)
			{
				ProtoFactory.Recycle(task);
			}
		}
		tasks.Clear();
		ResetLv();
		ResetExp();
		colors = null;
		ResetHad();
		ResetRewardedLv();
		colorfuls = null;
		ResetReportRewardTimes();
		ResetSelectedColorful();
		ResetSurveyCount();
		ResetObtainCount();
		ResetSource();
	}
}
