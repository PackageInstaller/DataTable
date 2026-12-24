namespace VGame.ModelView
{
	public class CharacterMainManager : MonoBehaviour
	{
		private CharacterAttachManager m_CharacterAttachManager;

		private int m_CharacterId;

		public int CharacterId
		{
			get
			{
				return m_CharacterId;
			}
			set
			{
				m_CharacterId = value;
			}
		}

		public CharacterAttachManager CharacterAttachManager
		{
			get
			{
								goto __obf_state_884_default;
				__obf_state_884_default:
					if ((UnityEngine.Object)(m_CharacterAttachManager) == (UnityEngine.Object)(null))
					{
						goto __obf_state_884_0;
					}
					goto IL_0022;
				__obf_state_884_0:
					m_CharacterAttachManager = GameObjectExt.GetOrAddComponent<CharacterAttachManager>((GameObject)(((UnityEngine.Component)(this)).gameObject));
					goto IL_0022;
				__obf_state_884_1:
					{
						return m_CharacterAttachManager;
					}
				IL_0022:
					goto __obf_state_884_1;


			}
		}

		public void Initialize(int characterId)
		{
			((CharacterMainManager)(this)).CharacterId = (characterId);
			((CharacterAttachManager)(((CharacterMainManager)(this)).CharacterAttachManager)).Init((((CharacterMainManager)(this)).GetIPId()), (characterId));
		}

		public int GetIPId()
		{
			CCharacter cCharacter = default;
						goto __obf_state_885_default;
			__obf_state_885_default:
				if (((CharacterMainManager)(this)).CharacterId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return -1;
				}
				goto __obf_state_885_0;
			__obf_state_885_0:
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((CharacterMainManager)(this)).CharacterId));
				if (cCharacter == null)
				{
					return -1;
				}
				goto __obf_state_885_1;
			__obf_state_885_1:
				return (int)((CCharacter)(cCharacter)).IpId;


		}
	}
}
