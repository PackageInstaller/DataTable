namespace Slate
{
	[Name("SayActionTrack")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("Dialogue")]
	public class SayActionTrack : ActorActionTrack
	{
		protected override void OnEnter()
		{
			((SayActionTrack)(this)).RegisterEvent();
		}

		protected override void OnExit()
		{
			((SayActionTrack)(this)).UnRegisterEvent();
		}

		private void RegisterEvent()
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).Register((Action<Evt_MuteSayAction>)(new Action<Evt_MuteSayAction>(OnMute)));
					((EventDispatcherComponent)(eventDispatcherComponent)).Register((Action<Evt_DisposeSayActionSndInstance>)(new Action<Evt_DisposeSayActionSndInstance>(OnDispose)));
					return;
				}
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UnRegisterEvent()
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegister((Action<Evt_MuteSayAction>)(new Action<Evt_MuteSayAction>(OnMute)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegister((Action<Evt_DisposeSayActionSndInstance>)(new Action<Evt_DisposeSayActionSndInstance>(OnDispose)));
					return;
				}
				num = 0;
			}
		}

		private void OnMute(Evt_MuteSayAction evt)
		{
			int num = 0;
			DialogueActorGroup dialogueActorGroup = default;
			SayAction sayAction = default;
			while (true)
			{
				switch (num)
				{
				default:
					dialogueActorGroup = ((CutsceneTrack)(this)).parent as DialogueActorGroup;
					if (!(UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (dialogueActorGroup.CharacterID == evt.CharacterID)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									sayAction = enumerator.Current as SayAction;
									if ((object)sayAction != null)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 1:
									((SayAction)(sayAction)).SetMute(((evt.Mute ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private void OnDispose(Evt_DisposeSayActionSndInstance evt)
		{
			int num = 0;
			DialogueActorGroup dialogueActorGroup = default;
			SayAction sayAction = default;
			while (true)
			{
				switch (num)
				{
				default:
					dialogueActorGroup = ((CutsceneTrack)(this)).parent as DialogueActorGroup;
					if (!(UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (dialogueActorGroup.CharacterID == evt.CharacterID)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 1:
									((SayAction)(sayAction)).DisposeSndInstance();
									break;
								default:
									sayAction = enumerator.Current as SayAction;
									if ((object)sayAction != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}
	}
}
