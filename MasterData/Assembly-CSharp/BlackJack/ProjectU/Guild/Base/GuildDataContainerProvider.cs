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

	public void _0024RG(IGuildBasicDataContainerBase p1)
	{
		_0024Tf = p1;
	}

	public void _0024sG(IGuildMembersDataContainerBase p1)
	{
		_0024uf = p1;
	}

	public void _0024SG(IGuildMomentDataContainerBase p1)
	{
		_0024Uf = p1;
	}

	public void _0024tG(IGuildMissionDataContainerBase p1)
	{
		_0024vf = p1;
	}

	public void _0024TG(IGuildLogDataContainerBase p1)
	{
		_0024Vf = p1;
	}

	public void _0024uG(IGuildActivityDataContainerBase p1)
	{
		_0024wf = p1;
	}

	public void _0024UG(IGuildOperationalActivityDataContainerBase p1)
	{
		_0024Wf = p1;
	}

	public void _0024vG(IGuildTalentDataContainerBase p1)
	{
		_0024xf = p1;
	}

	public void _0024VG(IGuildExpeditionTeamDataContainerBase p1)
	{
		_0024Xf = p1;
	}

	public void _0024wG(IGuildBattlePveDataContainerBase p1)
	{
		_0024Yf = p1;
	}

	public void _0024WG(IGuildGuildBattleDataContainerBase p1)
	{
		_0024yf = p1;
	}

	public IGuildBasicDataContainerBase _0024oDC()
	{
		return _0024Tf;
	}

	public IGuildMembersDataContainerBase _0024ODC()
	{
		return _0024uf;
	}

	public IGuildMomentDataContainerBase _0024pDC()
	{
		return _0024Uf;
	}

	public IGuildMissionDataContainerBase _0024PDC()
	{
		return _0024vf;
	}

	public IGuildLogDataContainerBase _0024qDC()
	{
		return _0024Vf;
	}

	public IGuildActivityDataContainerBase _0024QDC()
	{
		return _0024wf;
	}

	public IGuildOperationalActivityDataContainerBase _0024rDC()
	{
		return _0024Wf;
	}

	public IGuildTalentDataContainerBase _0024RDC()
	{
		return _0024xf;
	}

	public IGuildExpeditionTeamDataContainerBase _0024sDC()
	{
		return _0024Xf;
	}

	public IGuildGuildBattleDataContainerBase _0024SDC()
	{
		return _0024yf;
	}

	public IGuildBattlePveDataContainerBase _0024tDC()
	{
		return _0024Yf;
	}
}
