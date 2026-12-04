using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class SendHealInfoReliable : BaseReliableMsg
{
	public uint TargetEntityId;

	public uint CasterEntityId;

	public FHealNum HealNum;

	public EHealWay HealWay;

	public uint OriginalSenderId;

	public List<int> TagId = new List<int>();

	public bool IsOverHealToArmor;

	public BDSource BDSource;

	public override void OnReset()
	{
		TargetEntityId = 0u;
		CasterEntityId = 0u;
		HealNum = default;
		HealWay = EHealWay.Default;
		TagId.Clear();
		BDSource = default;
	}
}
