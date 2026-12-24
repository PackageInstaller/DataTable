namespace VGame.Battle.Model.Audio
{
	public class VGameAudioPlay : MonoBehaviour
	{
		public int[] EnablePlayId;

		public int[] DisablePlayId;

		public SoundType SoundT;

		private void OnEnable()
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_857_default;
			__obf_state_857_5:
				((VGameAudioPlay)(this)).PlayNoCondition((num2));
				goto IL_003c;
			__obf_state_857_3:
				num3 += 1;
				goto IL_005c;
			__obf_state_857_2:
				num3 = 0;
				goto IL_005c;
			__obf_state_857_default:
				if (EnablePlayId != null)
				{
					goto __obf_state_857_2;
				}
				return;
			__obf_state_857_1:
				if (num3 < EnablePlayId.Length)
				{
					goto __obf_state_857_0;
				}
				return;
			__obf_state_857_0:
				{
					num2 = EnablePlayId[num3];
					if (num2 > 0)
					{
						goto __obf_state_857_5;
					}
					goto IL_003c;
				}
			IL_005c:
				goto __obf_state_857_1;
			IL_003c:
				goto __obf_state_857_3;


		}

		private void OnDisable()
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_858_default;
			__obf_state_858_5:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_005f;
			__obf_state_858_0:
				if (num3 >= DisablePlayId.Length)
				{
					return;
				}
				goto __obf_state_858_1;
			__obf_state_858_1:
				num2 = DisablePlayId[num3];
				if (num2 > 0)
				{
					goto __obf_state_858_2;
				}
				goto IL_004f;
			__obf_state_858_default:
				if (DisablePlayId != null)
				{
					goto __obf_state_858_3;
				}
				return;
			__obf_state_858_3:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_005f;
			__obf_state_858_2:
				{
					((VGameAudioPlay)(this)).PlayNoCondition((num2));
					goto IL_004f;
				}
			IL_005f:
				goto __obf_state_858_0;
			IL_004f:
				goto __obf_state_858_5;


		}

		public void PlayNoCondition(int soundId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((SoundT != SoundType.SFX) ? 0 : 1);
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((soundId), (HashSet<ulong>)(null), ((ulong)((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).GetInstanceID()), (((byte)(1))) != 0, (GameObject)(((UnityEngine.Component)(this)).gameObject), (-1));
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)((int)SoundT), (soundId), ((ulong)((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).GetInstanceID()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (GameObject)(((UnityEngine.Component)(this)).gameObject));
					return;
				}
			}
		}
	}
}
