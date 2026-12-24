namespace Slate.ActionClips
{
	[Name("角色透视矫正")]
	[Category("Character")]
	[Description("启用或禁用角色透视矫正组件")]
	public class PerspectiveRemovalClip : ActorActionClip
	{
		[SerializeField]
		public bool enable;

		protected override void OnEnter()
		{
			PerspectiveRemoval perspectiveRemoval = default;
						goto __obf_state_461_default;
			__obf_state_461_2:
				perspectiveRemoval = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentInChildren<PerspectiveRemoval>();
				if ((UnityEngine.Object)(perspectiveRemoval) != (UnityEngine.Object)(null))
				{
					goto __obf_state_461_0;
				}
				return;
			__obf_state_461_0:
				((Behaviour)(perspectiveRemoval)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_461_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_461_2;
				}
				return;


		}
	}
}
