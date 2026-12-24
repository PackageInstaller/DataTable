namespace VGame.Model
{
	public class CharacterTeamSlot : ICloneable
	{
		private int CharacterID;

		private int OverrideCharacterID;

		private int SpeakerPosition;

		private GameObject go;

		private Vector3 _positionOffset;

		private Vector3 _rotation;

		private StoryCharacterData _characterData;

		public CharacterTeamSlot(int characterID)
		{
			CharacterID = characterID;
			OverrideCharacterID = -1;
			SpeakerPosition = -1;
			_characterData = new StoryCharacterData
			{
				CharacterID = characterID,
				Position = -1,
				CharacterEnum = (cfg.ip_character.IPCharacterEnum)(0),
				FormInTeam = (cfg.Cultivation.EFormInTeam)ExprUtility.Multiply((-1691519837), (0)),
				PendantUnlocked = ((byte)(0) != 0)
			};
		}

		public CharacterTeamSlot(int characterID, StoryCharacterData _data)
		{
			CharacterID = characterID;
			OverrideCharacterID = -1;
			SpeakerPosition = -1;
			_characterData = new StoryCharacterData
			{
				CharacterID = characterID,
				Position = _data.Position,
				CharacterEnum = _data.CharacterEnum,
				FormInTeam = _data.FormInTeam,
				PendantUnlocked = _data.PendantUnlocked
			};
		}

		public void SetOverrideCharacterID(int characterID)
		{
			OverrideCharacterID = characterID;
		}

		public void SetGameObject(GameObject go)
		{
			this.go = go;
		}

		public int GetCurrentCharacterID()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return OverrideCharacterID;
				case 2:
					return CharacterID;
				}
				num = ((OverrideCharacterID <= 0) ? 2 : 1);
			}
		}

		public void SetSpeakerPosition(int position)
		{
			SpeakerPosition = position;
		}

		public int GetSpeakerPosition()
		{
			return SpeakerPosition;
		}

		public GameObject GetCharacterGameObject()
		{
			return go;
		}

		public object Clone()
		{
			return new CharacterTeamSlot(CharacterID, _characterData)
			{
				OverrideCharacterID = OverrideCharacterID,
				go = go
			};
		}

		public void SetPositionOffset(Vector3 positionOffset)
		{
			_positionOffset = positionOffset;
		}

		public Vector3 GetPositionOffset()
		{
			return _positionOffset;
		}

		public void SetRotation(Vector3 rotation)
		{
			_rotation = rotation;
		}

		public Vector3 GetRotation()
		{
			return _rotation;
		}

		public int GetPosition()
		{
			return _characterData.Position;
		}

		public bool GetPendantUnlocked()
		{
			return _characterData.PendantUnlocked;
		}

		public cfg.ip_character.IPCharacterEnum GetCharacterEnum()
		{
			return _characterData.CharacterEnum;
		}
	}
}
