namespace VGame.ModelView
{
	public class CamLookRootComponent : MonoBehaviour
	{
		public Transform Bip;

		public float YMin;

		public float YMax;

		private float lastY;

		private float YDefault;

		private float initOffsetY;

		private bool bSetTransfrom;

		public bool bPreBattle;

		private void Update()
		{
			((CamLookRootComponent)(this)).UpdatePosition();
		}

		public static void GetNeedBonesPaths(int configID, List<string> paths)
		{
			CCharacter cCharacter = default;
						goto __obf_state_874_default;
			__obf_state_874_3:
				if (((CCharacter)(cCharacter)).PrebattleLookAt != "Bip001/Bip001_Pelvis")
				{
					goto __obf_state_874_0;
				}
				return;
			__obf_state_874_2:
				paths.Add("Root/Bip01_Pelvis");
				goto IL_003a;
			__obf_state_874_0:
				paths.Add("Bip001/Bip001_Pelvis");
				return;
			__obf_state_874_default:
				{
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configID));
					paths.Add(((CCharacter)(cCharacter)).PrebattleLookAt);
					if (((CCharacter)(cCharacter)).PrebattleLookAt != "Root/Bip01_Pelvis")
					{
						goto __obf_state_874_2;
					}
					goto IL_003a;
				}
			IL_003a:
				goto __obf_state_874_3;


		}

		public void InitBip(string lookAt = "")
		{
			Transform transform = default;
			Transform transform2 = default;
						goto __obf_state_875_default;
			__obf_state_875_3:
				transform = ((Transform)(((UnityEngine.Component)(transform2)).transform)).Find((string)(lookAt));
				goto IL_005b;
			__obf_state_875_default:
				transform2 = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).parent;
				transform = null;
				if (!((string)(lookAt)).IsNullOrWhitespace())
				{
					goto __obf_state_875_3;
				}
				goto IL_005b;
			__obf_state_875_0:
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_875_6;
				}
				goto IL_0043;
			__obf_state_875_2:
				transform = ((Transform)(((UnityEngine.Component)(transform2)).transform)).Find((string)("Root/Bip01_Pelvis"));
				goto IL_0053;
			__obf_state_875_4:
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_875_2;
				}
				goto IL_0053;
			__obf_state_875_6:
				transform = ((Transform)(((UnityEngine.Component)(transform2)).transform)).Find((string)("Bip001/Bip001_Pelvis"));
				goto IL_0043;
			__obf_state_875_5:
				{
					((CamLookRootComponent)(this)).SetBip((Transform)(transform), (2146366829), (-1626421027));
					return;
				}
			IL_005b:
				goto __obf_state_875_4;
			IL_0053:
				goto __obf_state_875_0;
			IL_0043:
				goto __obf_state_875_5;


		}

		public void SetBip(Transform _bip, float _yMin = -1.5f, float _yMax = 0.618f)
		{
						goto __obf_state_876_default;
			__obf_state_876_0:
				if (_yMax > 1913848805)
				{
					goto __obf_state_876_2;
				}
				goto IL_0067;
			__obf_state_876_default:
				Bip = _bip;
				if (_yMin < 1913848805)
				{
					goto __obf_state_876_4;
				}
				goto IL_0056;
			__obf_state_876_4:
				YMin = _yMin;
				goto IL_0056;
			__obf_state_876_2:
				YMax = _yMax;
				goto IL_0067;
			__obf_state_876_3:
				{
					YDefault = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position.y - ((Transform)(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).parent)).position.y;
					initOffsetY = ((Transform)(_bip)).position.y - ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position.y;
					return;
				}
			IL_0067:
				goto __obf_state_876_3;
			IL_0056:
				goto __obf_state_876_0;


		}

		public void UpdatePosition()
		{
			int num = 4;
			float num2 = default;
			bool flag = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(num2 * lastY < 1913848805))
					{
						goto IL_00a4;
					}
					goto IL_0160;
				case 6:
					if (num2 < YMin)
					{
						goto IL_0111;
					}
					num = 9;
					break;
				case 5:
					flag = (byte)(1) != 0;
					goto IL_00a4;
				case 2:
					flag = (byte)(1) != 0;
					goto IL_00a4;
				case 9:
					if (!(Mathf.Abs((num2)) < Mathf.Abs((lastY))))
					{
						num = 0;
						break;
					}
					goto IL_0160;
				case 8:
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (vector);
					lastY = num2;
					return;
				default:
					if ((UnityEngine.Object)(Bip) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					num = ((!bPreBattle) ? 7 : 1);
					break;
				case 1:
				{
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).localRotation = (Quaternion.identity);
					Transform transform = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).parent;
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (new Vector3(((Transform)(Bip)).position.x, ((Transform)(Bip)).position.y, ((Transform)(transform)).position.z));
					return;
				}
				case 7:
					{
						vector = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position;
						vector.y = ((Transform)(Bip)).position.y - initOffsetY;
						num2 = vector.y - ((Transform)(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).parent)).position.y - YDefault;
						flag = (byte)(0) != 0;
						if (!(num2 > YMax))
						{
							num = 6;
							break;
						}
						goto IL_0111;
					}
					IL_0111:
					num = 5;
					break;
					IL_00a4:
					if (flag)
					{
						num = 8;
						break;
					}
					return;
					IL_0160:
					num = 2;
					break;
				}
			}
		}
	}
}
