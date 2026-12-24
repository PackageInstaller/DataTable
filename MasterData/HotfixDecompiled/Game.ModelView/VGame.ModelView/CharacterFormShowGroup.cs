namespace VGame.ModelView
{
	public class CharacterFormShowGroup : MonoBehaviour
	{
		[Serializable]
		public class Group
		{
			public string[] showNodeNames;

			public string[] hideNodeNames;
		}

		[SerializeField]
		private Group[] groups;

		private int _currentIndex = -1;

		private Dictionary<string, List<Transform>> _nameToTransforms;

		private ModelFrameSequencePlayer _frameSeqPlayer;

		private HashSet<string> _warnedMissingNames;

		private bool _initialized;

		private CharMaterialController _charController;

		private void Awake()
		{
			((CharacterFormShowGroup)(this)).Initialize();
		}

		private void Initialize()
		{
			int num = 5;
			int num2 = default;
			Transform[] array = default;
			List<Transform> value = default;
			Transform transform = default;
			string key = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 < array.Length) ? 0 : 4);
					break;
				case 6:
					value.Add(transform);
					goto IL_015a;
				case 0:
					transform = array[num2];
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_015a;
				case 2:
					num2 += 1;
					goto IL_0173;
				case 3:
					_initialized = (byte)(1) != 0;
					_nameToTransforms = new Dictionary<string, List<Transform>>(64);
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<Transform>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = 0;
					goto IL_0173;
				case 1:
					value = new List<Transform>(2);
					_nameToTransforms[key] = value;
					goto IL_0045;
				case 7:
					key = ((UnityEngine.Object)(transform)).name;
					if (!_nameToTransforms.TryGetValue(key, out value))
					{
						num = 1;
						break;
					}
					goto IL_0045;
				default:
					if (!_initialized)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					{
						_frameSeqPlayer = ((UnityEngine.Component)(this)).GetComponentInChildren<ModelFrameSequencePlayer>((((byte)(1))) != 0);
						_charController = ((UnityEngine.Component)(this)).GetComponentInChildren<CharMaterialController>((((byte)(1))) != 0);
						return;
					}
					IL_015a:
					num = 2;
					break;
					IL_0045:
					num = 6;
					break;
					IL_0173:
					num = 8;
					break;
				}
			}
		}

		public void Apply(int formValue)
		{
						goto __obf_state_880_default;
			__obf_state_880_6:
				if (formValue < groups.Length)
				{
					goto __obf_state_880_0;
				}
				goto IL_007a;
			__obf_state_880_2:
				Log.Error((string)(ZString.Format((string)("[CharacterFormShowGroup] 收到未配置的变身状态 formValue={0}, groups.Length={1}, GameObject={2}, 回退到 0"), (formValue), (groups.Length), (string)(((UnityEngine.Object)(this)).name))));
				formValue = ExprUtility.Multiply((-1691519837), (0));
				goto IL_006a;
			__obf_state_880_3:
				if (formValue >= 0)
				{
					goto __obf_state_880_6;
				}
				goto IL_007a;
			__obf_state_880_0:
				if (groups[formValue] != null)
				{
					goto IL_006a;
				}
				goto IL_007a;
			__obf_state_880_5:
				if (formValue == _currentIndex)
				{
					return;
				}
				goto __obf_state_880_4;
			__obf_state_880_8:
				((Behaviour)(_frameSeqPlayer)).enabled = ((((uint)formValue > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0052;
			__obf_state_880_1:
				if (groups.Length != 0)
				{
					goto __obf_state_880_3;
				}
				goto IL_0193;
			__obf_state_880_default:
				((CharacterFormShowGroup)(this)).Initialize();
				if (groups != null)
				{
					goto __obf_state_880_1;
				}
				goto IL_0193;
			__obf_state_880_4:
				if ((UnityEngine.Object)(_frameSeqPlayer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_880_8;
				}
				goto IL_0052;
			__obf_state_880_9:
				Log.Error((string)(ZString.Format((string)("[CharacterFormShowGroup] groups 未配置任何变身状态, GameObject={0}"), (string)(((UnityEngine.Object)(this)).name))));
				return;
			__obf_state_880_10:
				{
					((CharacterFormShowGroup)(this)).ApplyGroup((CharacterFormShowGroup.Group)(groups[formValue]));
					_currentIndex = formValue;
					return;
				}
			IL_007a:
				goto __obf_state_880_2;
			IL_0193:
				goto __obf_state_880_9;
			IL_006a:
				goto __obf_state_880_5;
			IL_0052:
				goto __obf_state_880_10;


		}

		private void ApplyGroup(Group g)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_881_default;
			__obf_state_881_5:
				((CharacterFormShowGroup)(this)).SetActiveByName((string)(g.hideNodeNames[num2]), (((byte)(0))) != 0);
				num2 += 1;
				goto IL_012a;
			__obf_state_881_2:
				if (num3 < g.showNodeNames.Length)
				{
					goto __obf_state_881_3;
				}
				return;
			__obf_state_881_7:
				num3 = 0;
				goto IL_00cb;
			__obf_state_881_0:
				if (g.showNodeNames != null)
				{
					goto __obf_state_881_7;
				}
				return;
			__obf_state_881_default:
				if (g.hideNodeNames != null)
				{
					goto __obf_state_881_6;
				}
				goto IL_00a8;
			__obf_state_881_1:
				if (num2 >= g.hideNodeNames.Length)
				{
					goto IL_00a8;
				}
				goto __obf_state_881_5;
			__obf_state_881_3:
				((CharacterFormShowGroup)(this)).SetActiveByName((string)(g.showNodeNames[num3]), (((byte)(1))) != 0);
				num3 += 1;
				goto IL_00cb;
			__obf_state_881_6:
				{
					num2 = 0;
					goto IL_012a;
				}
			IL_012a:
				goto __obf_state_881_1;
			IL_00a8:
				goto __obf_state_881_0;
			IL_00cb:
				goto __obf_state_881_2;


		}

		private void SetActiveByName(string nodeName, bool active)
		{
			GameObject gameObject = default;
			Transform transform = default;
			int num2 = default;
			List<Transform> value = default;
						goto __obf_state_882_default;
			__obf_state_882_4:
				gameObject = ((UnityEngine.Component)(transform)).gameObject;
				if ((UnityEngine.Object)(_charController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_882_10;
				}
				goto IL_0181;
			__obf_state_882_2:
				((CharacterFormShowGroup)(this)).WarnMissing((string)(nodeName));
				return;
			__obf_state_882_8:
				if (((GameObject)(gameObject)).activeSelf != active)
				{
					goto __obf_state_882_7;
				}
				goto IL_0126;
			__obf_state_882_default:
				if (!string.IsNullOrEmpty(nodeName))
				{
					goto __obf_state_882_6;
				}
				return;
			__obf_state_882_10:
				if (((CharMaterialController)(_charController)).SetCharRenderEnable((GameObject)(gameObject), (string)(nodeName), ((active ? ((byte)1) : ((byte)0))) != 0))
				{
					goto IL_0126;
				}
				goto IL_0181;
			__obf_state_882_5:
				if (num2 >= value.Count)
				{
					return;
				}
				goto __obf_state_882_11;
			__obf_state_882_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_018d;
			__obf_state_882_11:
				transform = value[num2];
				if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_882_4;
				}
				goto IL_0126;
			__obf_state_882_6:
				if (_nameToTransforms.TryGetValue(nodeName, out value) && value != null)
				{
					goto __obf_state_882_1;
				}
				goto IL_00a0;
			__obf_state_882_1:
				if (value.Count != 0)
				{
					goto __obf_state_882_0;
				}
				goto IL_00a0;
			__obf_state_882_7:
				((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0126;
			__obf_state_882_0:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018d;
				}
			IL_0181:
				goto __obf_state_882_8;
			IL_00a0:
				goto __obf_state_882_2;
			IL_0126:
				goto __obf_state_882_3;
			IL_018d:
				goto __obf_state_882_5;


		}

		private void WarnMissing(string nodeName)
		{
						goto __obf_state_883_default;
			__obf_state_883_0:
				_warnedMissingNames = new HashSet<string>();
				goto IL_004e;
			__obf_state_883_default:
				if (_warnedMissingNames == null)
				{
					goto __obf_state_883_0;
				}
				goto IL_004e;
			__obf_state_883_3:
				if (!((HashSet<string>)(_warnedMissingNames)).Add((string)(nodeName)))
				{
					return;
				}
				goto __obf_state_883_2;
			__obf_state_883_2:
				{
					Log.Warning((string)(ZString.Format((string)("[CharacterFormShowGroup] 未找到名为 '{0}' 的子节点, GameObject={1}"), (string)(nodeName), (string)(((UnityEngine.Object)(this)).name))));
					return;
				}
			IL_004e:
				goto __obf_state_883_3;


		}
	}
}
