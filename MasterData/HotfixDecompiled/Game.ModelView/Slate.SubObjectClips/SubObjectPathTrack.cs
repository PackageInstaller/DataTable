namespace Slate.SubObjectClips
{
	[Attachable(new System.Type[]
	{
		typeof(ActorGroup),
		typeof(CharacterActorGroup)
	})]
	[Icon(typeof(GameObject))]
	public class SubObjectPathTrack : CutsceneTrack
	{
		[Tooltip("相对场景父级的路径。也兼容 Hierarchy 右键 Copy Path 的格式（即包含场景父级自身名字作为第一段）。")]
		public string childPath;

		private GameObject m_targetGameObject;

		private string m_resolvedPath;

		public GameObject TargetGameObject
		{
			get
			{
								goto __obf_state_428_default;
				__obf_state_428_default:
					if (!(UnityEngine.Object)(m_targetGameObject) == (UnityEngine.Object)(null))
					{
						goto __obf_state_428_3;
					}
					goto IL_0076;
				__obf_state_428_3:
					if (m_resolvedPath != childPath)
					{
						goto IL_0076;
					}
					goto IL_0086;
				__obf_state_428_2:
					m_targetGameObject = ((SubObjectPathTrack)(this)).FindChildByPath((string)(childPath), (Transform)(null));
					m_resolvedPath = childPath;
					goto IL_0086;
				__obf_state_428_0:
					{
						return m_targetGameObject;
					}
				IL_0086:
					goto __obf_state_428_0;
				IL_0076:
					goto __obf_state_428_2;


			}
		}

		protected override bool OnInitialize()
		{
			return (byte)(1) != 0;
		}

		public GameObject FindChildByPath(string path, Transform parent = null)
		{
			int num = 5;
			Transform transform = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return null;
				case 4:
					parent = ((GameObject)(((CutsceneTrack)(this)).actor)).transform;
					goto IL_00ab;
				case 0:
					return ((UnityEngine.Component)(parent)).gameObject;
				case 2:
					return ((UnityEngine.Component)(transform)).gameObject;
				case 6:
					transform = ((Transform)(parent)).Find((string)(path));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 8:
					text2 = ((UnityEngine.Object)(parent)).name;
					num = ((!(path == text2)) ? 9 : 0);
					break;
				default:
					if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00ab;
				case 3:
					if (!string.IsNullOrEmpty(path))
					{
						num = 8;
						break;
					}
					return null;
				case 9:
					text = text2 + "/";
					if (path.StartsWith(text))
					{
						num = 7;
						break;
					}
					goto IL_00d8;
				case 10:
					if ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00ab;
				case 7:
					{
						path = path.Substring(text.Length);
						goto IL_00d8;
					}
					IL_00d8:
					num = 6;
					break;
					IL_00ab:
					num = 1;
					break;
				}
			}
		}
	}
}
