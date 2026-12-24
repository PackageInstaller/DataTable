namespace Slate.ActionClips
{
	[Category("角色挂点")]
	[Name("绑定特效 - 新")]
	[Description("此clip用于绑定角色挂点特效")]
	[Attachable(new System.Type[] { typeof(EffectTrack) })]
	public class CharacterEffectAction : EffectAction
	{
		public Transform vfxNode;

		public string vfxNodeName;

		[HideInInspector]
		protected override GameObject effectRoot
		{
			get
			{
								goto __obf_state_471_default;
				__obf_state_471_4:
					if ((UnityEngine.Object)(((Transform)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent)).Find((string)("CharacterEffectRoot"))) != (UnityEngine.Object)(null))
					{
						goto __obf_state_471_3;
					}
					goto IL_0066;
				__obf_state_471_3:
					_effectRoot = ((UnityEngine.Component)(((Transform)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent)).Find((string)("CharacterEffectRoot")))).gameObject;
					goto IL_0066;
				__obf_state_471_default:
					if ((UnityEngine.Object)(_effectRoot) == (UnityEngine.Object)(null))
					{
						goto __obf_state_471_4;
					}
					goto IL_006e;
				__obf_state_471_0:
					if ((UnityEngine.Object)(_effectRoot) == (UnityEngine.Object)(null))
					{
						goto __obf_state_471_5;
					}
					goto IL_006e;
				__obf_state_471_5:
					{
						GameObject gameObject = new GameObject("CharacterEffectRoot");
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent));
						_effectRoot = gameObject;
						goto IL_006e;
					}
				__obf_state_471_2:
					{
						return _effectRoot;
					}
				IL_0066:
					goto __obf_state_471_0;
				IL_006e:
					goto __obf_state_471_2;


			}
		}

		protected override void OnCreate()
		{
			isSelectActor = (byte)(0) != 0;
		}

		protected override void AttachToVfxNode()
		{
						goto __obf_state_472_default;
			__obf_state_472_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_472_1;
				}
				return;
			__obf_state_472_2:
				((EffectAction)(this)).SetParent((Transform)(vfxNode));
				vfxNodeName = ((UnityEngine.Object)(vfxNode)).name;
				return;
			__obf_state_472_1:
				if ((UnityEngine.Object)(vfxNode))
				{
					goto __obf_state_472_2;
				}
				return;


		}

		protected override void LeaveVfxNode()
		{
						goto __obf_state_473_default;
			__obf_state_473_1:
				((EffectAction)(this)).SetParent((Transform)(((GameObject)(((EffectAction)(this)).effectRoot)).transform));
				return;
			__obf_state_473_0:
				if ((UnityEngine.Object)(((EffectAction)(this)).effectRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_473_1;
				}
				return;
			__obf_state_473_default:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_473_0;
				}
				return;


		}

		public List<Transform> GetAllVfxNodeList()
		{
			int num2 = default;
			Transform[] array = default;
			List<Transform> list = default;
			Transform transform = default;
						goto __obf_state_474_default;
			__obf_state_474_2:
				if (num2 < array.Length)
				{
					goto __obf_state_474_5;
				}
				return list;
			__obf_state_474_5:
				transform = array[num2];
				if (((UnityEngine.Object)(transform)).name.Contains("VFX_"))
				{
					goto __obf_state_474_7;
				}
				goto IL_00a4;
			__obf_state_474_default:
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_474_6;
				}
				return null;
			__obf_state_474_6:
				list = new List<Transform>();
				if ((UnityEngine.Object)(((EffectAction)(this)).effectRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_474_0;
				}
				goto IL_00f0;
			__obf_state_474_4:
				num2 += 1;
				goto IL_005e;
			__obf_state_474_3:
				array = ((UnityEngine.Component)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).GetComponentsInChildren<Transform>();
				num2 = 0;
				goto IL_005e;
			__obf_state_474_0:
				list.Add(((GameObject)(((EffectAction)(this)).effectRoot)).transform);
				goto IL_00f0;
			__obf_state_474_7:
				{
					list.Add(transform);
					goto IL_00a4;
				}
			IL_005e:
				goto __obf_state_474_2;
			IL_00f0:
				goto __obf_state_474_3;
			IL_00a4:
				goto __obf_state_474_4;


		}
	}
}
