using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CharacterDataSection : CharacterDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		CharacterDataSectionNtf characterDataSectionNtf = p1 as CharacterDataSectionNtf;
		_0024PCb((ushort)characterDataSectionNtf.Version, (ushort)characterDataSectionNtf.Version);
		for (int i = 0; i < characterDataSectionNtf.CharacterInfoList.Count; i++)
		{
			CharacterInfo p2 = PBTransformer._0024yyb(characterDataSectionNtf.CharacterInfoList.get_Item(i));
			_0024Zvc(p2);
		}
		HiddenCharacterSkins.Clear();
		foreach (HiddenCharacterSkinInfo hiddenCharacterSkin in characterDataSectionNtf.HiddenCharacterSkins)
		{
			HiddenCharacterSkins.set_Item(hiddenCharacterSkin.CharId, new List<int>(hiddenCharacterSkin.SkinIds));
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
			m_exclusiveMaterialExchange.Add(PBTransformer._0024KYb(item));
		}
		foreach (ProKillEffectInfo killEffectInfo2 in characterDataSectionNtf.KillEffectInfoList)
		{
			KillEffectInfo killEffectInfo = PBTransformer._0024lYb(killEffectInfo2);
			m_killEffectDict.set_Item(killEffectInfo.KillEffectId, killEffectInfo);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_characterCache._0024KNb();
		m_id2CacheIndex.Clear();
		m_listCollections.Clear();
		m_exclusiveMaterialExchange.Clear();
		m_killEffectDict.Clear();
	}
}
