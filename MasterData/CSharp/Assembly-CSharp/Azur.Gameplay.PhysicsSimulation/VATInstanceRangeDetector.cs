using Azur.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class VATInstanceRangeDetector : RangeDetectorBase
{
	public VATInstance instance { get; private set; }

	public override bool isValid => instance;

	public override string typeName => "VATInstanceRangeDetector";

	public override Transform transform
	{
		get
		{
			if (!instance)
			{
				return null;
			}
			return instance.transform;
		}
	}

	protected override bool OnInit(RangeDetectorInitDataBase data)
	{
		if (!(data is VATInstanceDetectorInitData vATInstanceDetectorInitData))
		{
			return false;
		}
		if (!vATInstanceDetectorInitData.instance)
		{
			return false;
		}
		instance = vATInstanceDetectorInitData.instance;
		instance.RemoveOnLogicActiveChangeListener(OnInstanceLogicSetActive);
		instance.AddOnLogicActiveChangeListener(OnInstanceLogicSetActive);
		return true;
	}

	public override void OnReset()
	{
		if ((bool)instance)
		{
			instance.RemoveOnLogicActiveChangeListener(OnInstanceLogicSetActive);
		}
		instance = null;
		base.OnReset();
	}

	private void OnInstanceLogicSetActive(bool active)
	{
		isActive = active;
	}

	public override string ToString()
	{
		string text = $"{typeName}: sid:{sid}-active:{isActive}-detectorType:{detectorType}" + "-VATInstance:" + instance.name + "-EnteredRanges:";
		if (m_InRangeItemSids != null && m_InRangeItemSids.Count > 0)
		{
			foreach (int inRangeItemSid in m_InRangeItemSids)
			{
				text += $"{inRangeItemSid},";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}
}
