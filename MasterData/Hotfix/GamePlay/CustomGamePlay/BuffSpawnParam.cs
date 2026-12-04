namespace CustomGamePlay;

public struct BuffSpawnParam(int _buffID, uint _targetEntityID, uint _casterEntityID, int _addStack, int _showPassiveSkillID = 0, BDSource BDSource = default(BDSource), int RankFactorThousand = 1000)
{
	public int BuffID = _buffID;

	public uint TargetEntityID = _targetEntityID;

	public uint CasterEntityID = _casterEntityID;

	public int AddStack = _addStack;

	public int ShowPassiveSkillID = _showPassiveSkillID;

	public BDSource BDSource = BDSource;

	public int RankFactorThousand = RankFactorThousand;
}
