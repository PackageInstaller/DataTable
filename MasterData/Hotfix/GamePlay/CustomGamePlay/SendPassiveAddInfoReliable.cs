using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class SendPassiveAddInfoReliable : BaseReliableMsg
{
	public uint CasterId;

	public uint TargetId;

	public int SkillId;

	public BDSource BDSource;

	public List<int> AddStack = new List<int>();

	public override void OnReset()
	{
		CasterId = 0u;
		TargetId = 0u;
		SkillId = 0;
		BDSource = default;
		AddStack.Clear();
	}
}
