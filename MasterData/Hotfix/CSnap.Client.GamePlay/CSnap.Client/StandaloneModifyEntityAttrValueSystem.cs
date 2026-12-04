using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class StandaloneModifyEntityAttrValueSystem : ExecuteSystemBase<Game>, ITearDownSystem, ISystem
{
	private List<StandaloneModifyAttrData> _modifyData = new List<StandaloneModifyAttrData>();

	private List<StandaloneModifyAttrData> _modifyNeedRemoveData = new List<StandaloneModifyAttrData>();

	public StandaloneModifyEntityAttrValueSystem()
		: base((IMatcher)null)
	{
		_modifyData.Clear();
		_modifyNeedRemoveData.Clear();
		Signals.Get<FlowModifyAttrSignal>().AddListener(RegisterModify);
		Signals.Get<FlowModifyAttrByListSignal>().AddListener(RegisterListModify);
	}

	public void TearDown()
	{
		_modifyData.Clear();
		_modifyNeedRemoveData.Clear();
		Signals.Get<FlowModifyAttrSignal>().RemoveListener(RegisterModify);
		Signals.Get<FlowModifyAttrByListSignal>().RemoveListener(RegisterListModify);
	}

	public void RegisterModify(StandaloneModifyAttrData attrData)
	{
		_modifyData.Add(attrData);
	}

	public void RegisterListModify(List<StandaloneModifyAttrData> attrDataList)
	{
		_modifyData.AddRange(attrDataList);
	}

	public override void Execute()
	{
		float commandFrameTime = GetWorld().CommandFrameTime;
		foreach (StandaloneModifyAttrData modifyDatum in _modifyData)
		{
			if (modifyDatum.LastTime == 0f)
			{
				modifyDatum.SetTime(commandFrameTime);
				continue;
			}
			if (!modifyDatum.CheckNeedModify())
			{
				_modifyNeedRemoveData.Add(modifyDatum);
				continue;
			}
			float modifyValue = modifyDatum.GetModifyValue(commandFrameTime);
			if (modifyValue != 0f)
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(GetWorld(), modifyDatum.EntityId, modifyDatum.Attr, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
				GamePlayStaticUtils.OverrideProperty(GetWorld(), modifyDatum.EntityId, modifyDatum.Attr, finalPropertyValue + modifyValue);
			}
		}
		foreach (StandaloneModifyAttrData modifyNeedRemoveDatum in _modifyNeedRemoveData)
		{
			_modifyData.Remove(modifyNeedRemoveDatum);
		}
	}
}
