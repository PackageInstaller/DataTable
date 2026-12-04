using System.Collections.Generic;
using CSnap.Client;
using cfg.common;

public struct LobbyRoleTrailingEffectInfo
{
	public int id;

	public List<LobbyVFXGObjInfo> listVFXInfo;

	public LobbyVFXGObjInfo speedyVFXInfo;

	private AvatarTrailingEffect _tbATE;

	public AvatarTrailingEffect tbATE
	{
		get
		{
			if (_tbATE == null)
			{
				_tbATE = PbConfigManager.GetTables().TbAvatarTrailingEffect.Get(id);
			}
			return _tbATE;
		}
	}

	public void PlaySpeedy()
	{
		if (!speedyVFXInfo.Equals(null))
		{
			if (!speedyVFXInfo.gObj.activeSelf)
			{
				speedyVFXInfo.gObj.SetActive(value: true);
			}
			speedyVFXInfo.Play();
		}
	}
}
