using CSnap.Client;
using Flux;

public class SkillMapperHelper
{
	public static SkillMapper _SkillMapper;

	public static bool _inited;

	public static void LoadSkillMapperAsset()
	{
		_inited = true;
		_SkillMapper = AssetFacade4Battle.LoadAsset<SkillMapper>("Assets/GameRes/GameResMobile/Battle/FluxSkill/SkillMapper.asset");
	}

	public static void Dispose()
	{
		_inited = false;
		_SkillMapper = null;
	}

	public static bool FindHashName(int hash, ref string skillName)
	{
		if (!_inited)
		{
			LoadSkillMapperAsset();
		}
		foreach (SkillMapperInfo item in _SkillMapper.hash2Name)
		{
			if (item.Hash == hash)
			{
				skillName = item.Name;
				return true;
			}
		}
		return false;
	}
}
