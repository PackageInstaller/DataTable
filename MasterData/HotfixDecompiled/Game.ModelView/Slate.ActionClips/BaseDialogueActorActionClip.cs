namespace Slate.ActionClips
{
	public abstract class BaseDialogueActorActionClip<T> : ActorActionClip where T : new()
	{
		public T DefaultConfig;

		[UnityEngine.Header("配置覆写【+号不新增只展开，展开后先选Key再Add】【优先级：角色>体型>性格>通用】")]
		public SerializedDictionary<IPCharacterEnum, T> CharacterConfigs = new SerializedDictionary<IPCharacterEnum, T>();

		public SerializedDictionary<EBodyType, T> BodyTypeConfigs = new SerializedDictionary<EBodyType, T>();

		public SerializedDictionary<CharacterNature, T> CharacterNatureConfigs = new SerializedDictionary<CharacterNature, T>();

		[NonSerialized]
		private DialogueActorGroup _cachedActorGroup;

		[NonSerialized]
		private bool _actorGroupCached;

		[NonSerialized]
		private bool _cfgCached;

		[NonSerialized]
		private bool _cachedHasCharacter;

		[NonSerialized]
		private int _cachedCharacterId;

		[NonSerialized]
		private T _cachedCfg;

		public override bool isValid => (byte)(1) != 0;

		public T GetCfg()
		{
			if (!_actorGroupCached)
			{
				Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
				_cachedActorGroup = (((object)transform != null) ? ((UnityEngine.Component)(transform)).GetComponent<DialogueActorGroup>() : null);
				_actorGroupCached = (byte)(1) != 0;
			}
			DialogueActorGroup cachedActorGroup = _cachedActorGroup;
			bool flag = TryGetCharacterId(cachedActorGroup, out var characterId);
			if (_cfgCached && _cachedHasCharacter == flag && _cachedCharacterId == characterId)
			{
				return _cachedCfg;
			}
			T val = ResolveCfg(cachedActorGroup, flag, characterId);
			_cfgCached = (byte)(1) != 0;
			_cachedHasCharacter = flag;
			_cachedCharacterId = characterId;
			_cachedCfg = val;
			return val;
		}

		private static bool TryGetCharacterId(DialogueActorGroup dialogueActorGroup, out int characterId)
		{
			characterId = 0;
			if ((UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null))
			{
				return (byte)(0) != 0;
			}
			if (dialogueActorGroup.CharacterID != 0)
			{
				characterId = dialogueActorGroup.CharacterID;
				return (byte)(1) != 0;
			}
			if (dialogueActorGroup.SlotID > 0 && Application.isPlaying)
			{
				StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent != null && ((StoryComponent)(storyComponent)).PreloadCharacterSlots != null && dialogueActorGroup.SlotID <= ((StoryComponent)(storyComponent)).PreloadCharacterSlots.Count)
				{
					CharacterTeamSlot characterTeamSlot = ((StoryComponent)(storyComponent)).PreloadCharacterSlots[dialogueActorGroup.SlotID - (1)];
					if (characterTeamSlot != null)
					{
						characterId = ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
						return (byte)(1) != 0;
					}
				}
			}
			return (byte)(0) != 0;
		}

		private T ResolveCfg(DialogueActorGroup dialogueActorGroup, bool hasCharacter, int characterId)
		{
			if ((UnityEngine.Object)(dialogueActorGroup) != (UnityEngine.Object)(null))
			{
				CCharacter cCharacter = (hasCharacter ? ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterId)) : null);
				if (cCharacter != null)
				{
					if (CharacterConfigs.TryGetValue(((CCharacter)(cCharacter)).IpId, out var value))
					{
						return value;
					}
					if (((CCharacter)(cCharacter)).BodyType != EBodyType.None && BodyTypeConfigs.TryGetValue(((CCharacter)(cCharacter)).BodyType, out var value2))
					{
						return value2;
					}
					CIPCharacter cIPCharacter = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
					if (cIPCharacter != null && CharacterNatureConfigs.TryGetValue(((CIPCharacter)(cIPCharacter)).CharacterNature, out var value3))
					{
						return value3;
					}
				}
			}
			if (DefaultConfig == null)
			{
				DefaultConfig = new T();
			}
			return DefaultConfig;
		}

		protected int GetCutsceneInstanceID()
		{
			return ((UnityEngine.Object)(((Slate.IDirector)(((Slate.ActionClip)(this)).root)).context)).GetInstanceID();
		}
	}
}
