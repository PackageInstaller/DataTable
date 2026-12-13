namespace BlackJack.ProjectU.Guild.Base;

public class GuildDataContainerProvider : IGuildDataContainerProvider
{
	private IGuildBasicDataContainerBase _0024Tf;

	private IGuildMembersDataContainerBase _0024uf;

	private IGuildMomentDataContainerBase _0024Uf;

	private IGuildMissionDataContainerBase _0024vf;

	private IGuildLogDataContainerBase _0024Vf;

	private IGuildActivityDataContainerBase _0024wf;

	private IGuildOperationalActivityDataContainerBase _0024Wf;

	private IGuildTalentDataContainerBase _0024xf;

	private IGuildExpeditionTeamDataContainerBase _0024Xf;

	private IGuildGuildBattleDataContainerBase _0024yf;

	private IGuildBattlePveDataContainerBase _0024Yf;

	public void _0024RG(IGuildBasicDataContainerBase _1)
	{
		_0024Tf = _1;
	}

	public void _0024sG(IGuildMembersDataContainerBase _1)
	{
		_0024uf = _1;
	}

	public void _0024SG(IGuildMomentDataContainerBase _1)
	{
		_0024Uf = _1;
	}

	public void _0024tG(IGuildMissionDataContainerBase _1)
	{
		_0024vf = _1;
	}

	public void _0024TG(IGuildLogDataContainerBase _1)
	{
		_0024Vf = _1;
	}

	public void _0024uG(IGuildActivityDataContainerBase _1)
	{
		_0024wf = _1;
	}

	public void _0024UG(IGuildOperationalActivityDataContainerBase _1)
	{
		_0024Wf = _1;
	}

	public void _0024vG(IGuildTalentDataContainerBase _1)
	{
		_0024xf = _1;
	}

	public void _0024VG(IGuildExpeditionTeamDataContainerBase _1)
	{
		_0024Xf = _1;
	}

	public void _0024wG(IGuildBattlePveDataContainerBase _1)
	{
		_0024Yf = _1;
	}

	public void _0024WG(IGuildGuildBattleDataContainerBase _1)
	{
		_0024yf = _1;
	}

	public IGuildBasicDataContainerBase _0024tCC()
	{
		return _0024Tf;
	}

	public IGuildMembersDataContainerBase _0024TCC()
	{
		return _0024uf;
	}

	public IGuildMomentDataContainerBase _0024uCC()
	{
		return _0024Uf;
	}

	public IGuildMissionDataContainerBase _0024UCC()
	{
		return _0024vf;
	}

	public IGuildLogDataContainerBase _0024vCC()
	{
		return _0024Vf;
	}

	public IGuildActivityDataContainerBase _0024VCC()
	{
		return _0024wf;
	}

	public IGuildOperationalActivityDataContainerBase _0024wCC()
	{
		return _0024Wf;
	}

	public IGuildTalentDataContainerBase _0024WCC()
	{
		return _0024xf;
	}

	public IGuildExpeditionTeamDataContainerBase _0024xCC()
	{
		return _0024Xf;
	}

	public IGuildGuildBattleDataContainerBase _0024XCC()
	{
		return _0024yf;
	}

	public IGuildBattlePveDataContainerBase _0024yCC()
	{
		return _0024Yf;
	}
}
