namespace VGame.ModelView
{
	[FriendOf(typeof(StoryComponent))]
	public class CharacterAttachManager : MonoBehaviour
	{
		public enum PointType
		{
			Pendant = 1
		}

		private int m_ip_id;

		private int m_CharacterId;

		public List<CharacterAttachPoint> m_CharacterAttachPoints = new List<CharacterAttachPoint>();

		public EventDispatcherComponent eventDispatcherComp;

		public void Init(int charIP_Id, int characterID)
		{
			int num = 1;
			StoryComponent storyComponent = default;
			ET.Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					storyComponent = ((Entity)(clientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((CharacterAttachManager)(this)).ShowPendant(((CharacterAttachManager.GetCharacterPendantState((StoryComponent)(storyComponent), (m_CharacterId)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				m_ip_id = charIP_Id;
				m_CharacterId = characterID;
				clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					return;
				}
				num = 2;
			}
		}

		public void ShowPendant(bool isShow)
		{
			int num = 0;
			CharacterAttachPoint current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_CharacterAttachPoints.Count == 0)
					{
						num = 2;
						break;
					}
					goto IL_0058;
				case 2:
					m_CharacterAttachPoints = ((IEnumerable<CharacterAttachPoint>)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<CharacterAttachPoint>())).ToList();
					goto IL_0058;
				case 1:
					{
						List<CharacterAttachPoint>.Enumerator enumerator = m_CharacterAttachPoints.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (current.PointType == (PointType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									case 2:
										((CharacterAttachPoint)(current)).ShowPoint(((isShow ? ((byte)1) : ((byte)0))) != 0);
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
					IL_0058:
					num = 1;
					break;
				}
			}
		}

		public static bool GetCharacterPendantState(StoryComponent self, int characterID)
		{
			int num = 1;
			CharacterTeamSlot characterTeamSlot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return ((CharacterTeamSlot)(characterTeamSlot)).GetPendantUnlocked();
				}
				characterTeamSlot = ((StoryComponent)(self)).CharacterSlots.Find((CharacterTeamSlot item) => ((CharacterTeamSlot)(item)).GetCurrentCharacterID() == characterID);
				num = ((characterTeamSlot == null) ? 2 : 0);
			}
		}
	}
}
