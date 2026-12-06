using System.Collections.Generic;
using UnityEngine;

public class EffectAttachOnUnitRecourd
{
	private class EffectRecord
	{
		public string effectId;

		public bool enable;

		public int durationRound;

		public int maxRound;

		public EffectRecord(string effectId, int maxRound)
		{
			this.effectId = effectId;
			enable = true;
			durationRound = 0;
			this.maxRound = maxRound;
		}

		public void RoundAdd()
		{
			if (++durationRound > maxRound)
			{
				enable = false;
			}
		}
	}

	private Dictionary<string, EffectRecord> _effectRoundRecord = new Dictionary<string, EffectRecord>();

	public void AddEffectRecord(string effectId, int maxRound)
	{
		Debug.LogError("格子效果触发:" + effectId);
		_effectRoundRecord.set_Item(effectId, new EffectRecord(effectId, maxRound));
	}

	public void UpdateEffectRecordRound()
	{
		foreach (KeyValuePair<string, EffectRecord> item in _effectRoundRecord)
		{
			item.Value.RoundAdd();
		}
	}

	public bool HasEnableEffect(string effectId)
	{
		return _effectRoundRecord.ContainsKey(effectId) && _effectRoundRecord.get_Item(effectId).enable;
	}
}
