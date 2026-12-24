namespace Slate
{
	public class DialogueActorGroup : CharacterHostActorGroup
	{
		[NonSerialized]
		public bool IgnoreActorSlot;

		[NonSerialized]
		public int CultivationPosition;

		public bool UseCultivationPosition;

		public int SlotID;

		[NonSerialized]
		public int CharacterID;

		[NonSerialized]
		public AvatarType avatarType;

		[NonSerialized]
		public int ShowSignBoardCharId = -1;

		public override int CharacterId => CharacterID;

		public override int SlotId => SlotID;

		public override int SignBoardCharacterId => ShowSignBoardCharId;

		public override AvatarType ActorAvatarType => avatarType;

		protected override bool ActorAutoActiveOnAcquire => (byte)(1) != 0;

		protected override GameObject AcquireActor(Cutscene cutscene)
		{
			int num = 0;
			GameObject gameObject = default;
			CBaseCharacter cBaseCharacter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return UnityEngine.Object.Instantiate((GameObject)(gameObject));
				case 4:
					num = ((!Application.isPlaying) ? 5 : 3);
					continue;
				case 7:
					if (ShowSignBoardCharId > 0)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 5:
					gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CUnit)(cBaseCharacter)).Prefab));
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 6);
					continue;
				case 1:
					UnityEngine.Debug.LogError(("Character Prefab Not Found"));
					return null;
				case 2:
					num2 = ShowSignBoardCharId;
					goto IL_004d;
				case 3:
					{
						return DialogueUtil.GetDialogueActorFromPool((num2));
					}
					IL_004d:
					num = 4;
					continue;
				}
				num2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetAvatarCharacterId((CharacterID), (AvatarType)((int)avatarType));
				cBaseCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById<CBaseCharacter>((num2));
				if (cBaseCharacter != null)
				{
					num = 7;
					continue;
				}
				return null;
			}
		}

		protected override void OnAfterBindActor(GameObject characterGo, Cutscene cutscene)
		{
			StationSlotLightingRuntime.ApplyActorCurrentStationLight((GameObject)(((CutsceneGroup)(this)).actor), (SlotID), (CultivationPosition), ((UseCultivationPosition ? ((byte)1) : ((byte)0))) != 0);
			((Cutscene)(cutscene)).ApplyNodeCharacterLightTemplate((DialogueActorGroup)(this));
			CutsceneFaceBlendShapePreload.PreloadAllFaceShapesForGroup((Slate.ActorGroup)(this));
		}

		public void ClearActor()
		{
			((CutsceneGroup)(this)).actor = (GameObject)(null);
			refDuplicateActor = null;
		}
	}
}
