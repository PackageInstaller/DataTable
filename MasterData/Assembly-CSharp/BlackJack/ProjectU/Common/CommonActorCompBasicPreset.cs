using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicPreset : CommonActorCompBasic
{
	private readonly Dictionary<PropertiesId, int> _0024zj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public CommonActorCompBasicPreset(ICommonActorCompOwner p1, ICommonActorBasicDataContainer p2, Dictionary<PropertiesId, Fix64> p3)
		: base(p1, p2)
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in p3)
		{
			_0024zj.Add(item.Key, (int)(long)item.Value);
		}
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		if (!_0024zj.ContainsKey(PropertiesId.PropertiesId_MovePointBaseMax))
		{
			m_basePropertiesProvider._0024eoC(PropertiesId.PropertiesId_MovePointBaseMax, out var p);
			_0024zj.Add(PropertiesId.PropertiesId_MovePointBaseMax, (int)(long)p);
		}
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			if (!_0024zj.ContainsKey(commonPropertyInfo.Id))
			{
				_0024zj.Add(commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		});
		characterPresetPropertiesProvider._0024GBb(_0024zj);
		m_propertiesProvider = characterPresetPropertiesProvider;
		return true;
	}

	public override void _0024koC()
	{
		base._0024koC();
		DebugUtility._0024VDb("预置基础:");
		foreach (KeyValuePair<PropertiesId, int> item in _0024zj)
		{
			DebugUtility._0024VDb("Property:" + item.Key.ToString() + " Value:" + item.Value);
		}
	}
}
