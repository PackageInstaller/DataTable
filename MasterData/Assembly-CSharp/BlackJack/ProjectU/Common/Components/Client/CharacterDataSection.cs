using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CharacterDataSection : CharacterDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CharacterDataSectionNtf characterDataSectionNtf = _1 as CharacterDataSectionNtf;
		_0024jcb((ushort)characterDataSectionNtf.Version, (ushort)characterDataSectionNtf.Version);
		for (int i = 0; i < characterDataSectionNtf.CharacterInfoList.Count; i++)
		{
			CharacterInfo characterInfo = PBTransformer._0024lXb(characterDataSectionNtf.CharacterInfoList.get_Item(i));
			_0024Jqc(characterInfo);
		}
		m_allCharBattlePower = characterDataSectionNtf.TotalBattlePower;
		foreach (int hXSkin in characterDataSectionNtf.HXSkins)
		{
			m_HXSkins.Add(hXSkin);
		}
		foreach (int collection in characterDataSectionNtf.Collections)
		{
			m_listCollections.Add(collection);
		}
		foreach (ProCharacterExclusiveMaterialExchangeInfo item in characterDataSectionNtf.ExclusiveMaterialExchangeInfo)
		{
			m_exclusiveMaterialExchange.Add(PBTransformer._0024XXb(item));
		}
		foreach (ProKillEffectInfo killEffectInfo2 in characterDataSectionNtf.KillEffectInfoList)
		{
			KillEffectInfo killEffectInfo = PBTransformer._0024yXb(killEffectInfo2);
			m_killEffectDict.set_Item(killEffectInfo.KillEffectId, killEffectInfo);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_characterCache._0024bnb();
		m_id2CacheIndex.Clear();
		m_listCollections.Clear();
		m_exclusiveMaterialExchange.Clear();
		m_killEffectDict.Clear();
	}
}
