using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboSurveyInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__surveyId;

	private uint? __pbn__score;

	[ProtoMember(1, Name = "survey_id")]
	public uint surveyId
	{
		get
		{
			return __pbn__surveyId.GetValueOrDefault();
		}
		set
		{
			__pbn__surveyId = value;
		}
	}

	[ProtoMember(2, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(3, Name = "data")]
	public List<KiboSurveyData> datas { get; } = new List<KiboSurveyData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSurveyId(uint surveyId)
	{
		if (!ProtoPoolBase.CheckDefault(surveyId))
		{
			this.surveyId = surveyId;
		}
	}

	public bool ShouldSerializeSurveyId()
	{
		return __pbn__surveyId.HasValue;
	}

	public void ResetSurveyId()
	{
		__pbn__surveyId = null;
	}

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSurveyId();
		ResetScore();
		foreach (KiboSurveyData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
	}
}
