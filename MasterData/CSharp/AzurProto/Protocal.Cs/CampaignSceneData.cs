using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignSceneData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sceneId;

	private CampaignSceneStatusType? __pbn__sceneStatus;

	private uint? __pbn__curStep;

	[ProtoMember(1, Name = "scene_id")]
	public uint sceneId
	{
		get
		{
			return __pbn__sceneId.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneId = value;
		}
	}

	[ProtoMember(2, Name = "scene_status")]
	[DefaultValue(CampaignSceneStatusType.CsstNormal)]
	public CampaignSceneStatusType sceneStatus
	{
		get
		{
			return __pbn__sceneStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneStatus = value;
		}
	}

	[ProtoMember(3, Name = "win_values")]
	public uint[] winValues { get; set; }

	[ProtoMember(4, Name = "cur_step")]
	public uint curStep
	{
		get
		{
			return __pbn__curStep.GetValueOrDefault();
		}
		set
		{
			__pbn__curStep = value;
		}
	}

	[ProtoMember(5, Name = "objs")]
	public List<WorldObj> objs { get; } = new List<WorldObj>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSceneId(uint sceneId)
	{
		if (!ProtoPoolBase.CheckDefault(sceneId))
		{
			this.sceneId = sceneId;
		}
	}

	public bool ShouldSerializeSceneId()
	{
		return __pbn__sceneId.HasValue;
	}

	public void ResetSceneId()
	{
		__pbn__sceneId = null;
	}

	public void SetSceneStatus(CampaignSceneStatusType sceneStatus)
	{
		if (!ProtoPoolBase.CheckDefault(in sceneStatus))
		{
			this.sceneStatus = sceneStatus;
		}
	}

	public bool ShouldSerializeSceneStatus()
	{
		return __pbn__sceneStatus.HasValue;
	}

	public void ResetSceneStatus()
	{
		__pbn__sceneStatus = null;
	}

	public void SetCurStep(uint curStep)
	{
		if (!ProtoPoolBase.CheckDefault(curStep))
		{
			this.curStep = curStep;
		}
	}

	public bool ShouldSerializeCurStep()
	{
		return __pbn__curStep.HasValue;
	}

	public void ResetCurStep()
	{
		__pbn__curStep = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSceneId();
		ResetSceneStatus();
		winValues = null;
		ResetCurStep();
		foreach (WorldObj obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
	}
}
