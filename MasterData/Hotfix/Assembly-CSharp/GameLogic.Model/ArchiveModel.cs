using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class ArchiveModel : IDataModel
{
	private List<GameData_CharacterVoice> _listVoice = new List<GameData_CharacterVoice>();

	public Buddy CurrentBuddy { get; set; }

	public GameData_CharacterVoice Voice { get; set; }

	public List<GameData_CharacterVoice> Voices => _listVoice;

	public void RefreshVoice(int type)
	{
		_listVoice.Clear();
		if (CurrentBuddy == null)
		{
			return;
		}
		List<GameData_CharacterVoice> characterVoiceList = DataMisc.GetCharacterVoiceList(CurrentBuddy.ID);
		for (int i = 0; i < characterVoiceList.Count; i++)
		{
			if (characterVoiceList.get_Item(i).combat == type)
			{
				_listVoice.Add(characterVoiceList.get_Item(i));
			}
		}
	}

	public void Reset()
	{
		CurrentBuddy = null;
		Voice = null;
	}

	public void Dispose()
	{
		CurrentBuddy = null;
		Voice = null;
		_listVoice.Clear();
		_listVoice = null;
	}
}
