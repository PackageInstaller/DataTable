using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicPreset : CommonActorCompBasic
{
	private readonly Dictionary<PropertiesId, int> _0024Yj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public CommonActorCompBasicPreset(ICommonActorCompOwner _1, ICommonActorBasicDataContainer _1, Dictionary<PropertiesId, Fix64> _1)
		: base(_1, _1)
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in _1)
		{
			_0024Yj.Add(item.Key, (int)(long)item.Value);
		}
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		if (!_0024Yj.ContainsKey(PropertiesId.PropertiesId_MovePointBaseMax))
		{
			m_basePropertiesProvider._0024FnC(PropertiesId.PropertiesId_MovePointBaseMax, out var );
			_0024Yj.Add(PropertiesId.PropertiesId_MovePointBaseMax, (int)(long));
		}
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			if (!_0024Yj.ContainsKey(commonPropertyInfo.Id))
			{
				_0024Yj.Add(commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		});
		characterPresetPropertiesProvider._0024Bbb(_0024Yj);
		m_propertiesProvider = characterPresetPropertiesProvider;
		return true;
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		DebugUtility._0024qdb("预置基础:");
		foreach (KeyValuePair<PropertiesId, int> item in _0024Yj)
		{
			DebugUtility._0024qdb("Property:" + item.Key.ToString() + " Value:" + item.Value);
		}
	}
}
