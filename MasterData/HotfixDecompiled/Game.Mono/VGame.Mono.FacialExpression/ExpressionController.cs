namespace VGame.Mono.FacialExpression
{
	[ExecuteInEditMode]
	public class ExpressionController : SerializedMonoBehaviour
	{
		public FacialExpressionConfig config;

		public CharMaterialController charMatCtl;

		public Dictionary<string, DecalProjector> DecalMap = new Dictionary<string, DecalProjector>();

		public Dictionary<string, GameObject> EffectMap = new Dictionary<string, GameObject>();

		private CharMaterialController.CharacterRendererData _faceRendererData;

		private SkinnedMeshRenderer _faceMesh;

		private readonly List<CharMaterialController.CharacterRendererData> _eyeExpressionRendererData = new List<CharMaterialController.CharacterRendererData>();

		private bool _isInitialized;

		private ActiveExpression _currentExpression;

		public SkinnedMeshRenderer FaceMesh => _faceMesh;

		public CharMaterialController.CharacterRendererData FaceRendererData => _faceRendererData;

		public IReadOnlyList<CharMaterialController.CharacterRendererData> EyeExpressionRendererData => _eyeExpressionRendererData;

		private void Initialize()
		{
			int num = 4;
			ExpressionController expressionController3 = default;
			object obj2 = default;
			ExpressionController expressionController2 = default;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			while (true)
			{
				ExpressionController expressionController;
				object obj;
				switch (num)
				{
				default:
					if (_isInitialized)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					expressionController3._faceMesh = obj2 as SkinnedMeshRenderer;
					((ExpressionController)(this)).CollectEyeExpressionRendererData((CharMaterialController)(charMatCtl), (List<CharMaterialController.CharacterRendererData>)(_eyeExpressionRendererData));
					goto IL_00d8;
				case 9:
					expressionController = expressionController2;
					obj = characterRendererData.renderer;
					goto IL_0179;
				case 2:
				{
					_faceRendererData = ((ExpressionController)(this)).GetFaceRendererData((CharMaterialController)(charMatCtl));
					CharMaterialController.CharacterRendererData faceRendererData = _faceRendererData;
					if (faceRendererData == null)
					{
						characterRendererData = faceRendererData;
						expressionController2 = this;
						num = 3;
					}
					else
					{
						characterRendererData = faceRendererData;
						expressionController2 = this;
						num = 9;
					}
					break;
				}
				case 0:
					if ((UnityEngine.Object)(charMatCtl) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00d8;
				case 7:
					if ((UnityEngine.Object)(charMatCtl) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00a1;
				case 3:
					expressionController = expressionController2;
					obj = null;
					goto IL_0179;
				case 1:
					if ((UnityEngine.Object)(config) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 6:
					charMatCtl = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).root)).GetComponentInParent<CharMaterialController>();
					goto IL_00a1;
				case 8:
					{
						_isInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0179:
					obj2 = obj;
					expressionController3 = expressionController;
					num = 5;
					break;
					IL_00a1:
					num = 0;
					break;
					IL_00d8:
					num = 8;
					break;
				}
			}
		}

		public ActiveExpression PlayExpression(string id, string characterPrefabPath = null)
		{
			int num = 8;
			StyleExpressionData styleExpressionData = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((ExpressionController)(this)).Initialize();
					goto IL_0080;
				default:
					if (!_isInitialized)
					{
						num = 7;
						break;
					}
					goto IL_0080;
				case 6:
					Log.LogWarning((string)("Expression config not found: " + id));
					return null;
				case 2:
					if (_currentExpression != null)
					{
						num = 0;
						break;
					}
					goto IL_004f;
				case 4:
					Log.LogWarning((string)("ExpressionController not initialized"));
					return null;
				case 1:
					styleExpressionData = ((FacialExpressionConfig)(config)).GetExpression((string)(id));
					num = ((styleExpressionData == null) ? 6 : 5);
					break;
				case 0:
					((ExpressionController)(this)).StopExpression((ActiveExpression)(_currentExpression));
					goto IL_004f;
				case 3:
					num = ((!_isInitialized) ? 4 : 2);
					break;
				case 5:
					{
						return _currentExpression = new ActiveExpression(this, styleExpressionData, characterPrefabPath);
					}
					IL_004f:
					num = 1;
					break;
					IL_0080:
					num = 3;
					break;
				}
			}
		}

		public void StopExpression(ActiveExpression exp)
		{
			if (exp == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_currentExpression = null;
					return;
				}
				((ActiveExpression)(exp)).CleanUp();
				if (_currentExpression == exp)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			int num = 0;
			ActiveExpression activeExpression = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ActiveExpression)(activeExpression)).SetEyeDecalsActive((((byte)(1))) != 0);
					return;
				}
				ActiveExpression currentExpression = _currentExpression;
				if (currentExpression == null)
				{
					activeExpression = currentExpression;
					num = 2;
				}
				else
				{
					activeExpression = currentExpression;
					num = 1;
				}
			}
		}

		private void OnDisable()
		{
			int num = 2;
			ActiveExpression activeExpression = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ActiveExpression)(activeExpression)).SetEyeDecalsActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				ActiveExpression currentExpression = _currentExpression;
				if (currentExpression == null)
				{
					activeExpression = currentExpression;
					num = 0;
				}
				else
				{
					activeExpression = currentExpression;
					num = 1;
				}
			}
		}

		private void OnDestroy()
		{
						goto __obf_state_478_default;
			__obf_state_478_1:
				((ActiveExpression)(_currentExpression)).CleanUp();
				_currentExpression = null;
				goto IL_001a;
			__obf_state_478_default:
				if (_currentExpression != null)
				{
					goto __obf_state_478_1;
				}
				goto IL_001a;
			__obf_state_478_0:
				{
					_faceRendererData = null;
					_faceMesh = null;
					_eyeExpressionRendererData.Clear();
					_isInitialized = (byte)(0) != 0;
					return;
				}
			IL_001a:
				goto __obf_state_478_0;


		}

		private CharMaterialController.CharacterRendererData GetFaceRendererData(CharMaterialController ctl)
		{
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			int num2 = default;
						goto __obf_state_479_default;
			__obf_state_479_3:
				{
					CharMaterialController.CharacterRendererData characterRendererData = characterRenderers[num2];
					if (characterRendererData.materialType == (CharMaterialController.MaterialType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return characterRendererData;
					}
					goto __obf_state_479_2;
				}
			__obf_state_479_2:
				num2 += 1;
				goto IL_0068;
			__obf_state_479_0:
				characterRenderers = ctl.CharacterRenderers;
				num2 = 0;
				goto IL_0068;
			__obf_state_479_4:
				if (num2 < characterRenderers.Length)
				{
					goto __obf_state_479_3;
				}
				return null;
			__obf_state_479_default:
				{
					if (ctl.CharacterRenderers == null)
					{
						return null;
					}
					goto __obf_state_479_0;
				}
			IL_0068:
				goto __obf_state_479_4;


		}

		private void CollectEyeExpressionRendererData(CharMaterialController ctl, List<CharMaterialController.CharacterRendererData> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 9;
			Material[] array = default;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			Material material = default;
			Material[] array2 = default;
			int num3 = default;
			int num2 = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			object obj = default;
			while (true)
			{
				Renderer renderer;
				switch (num)
				{
				case 7:
					array = ((Renderer)(characterRendererData.renderer)).sharedMaterials;
					if (array != null)
					{
						num = 4;
						continue;
					}
					goto IL_01c1;
				case 6:
					material = array2[num3];
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0191;
				case 3:
					results.Add(characterRendererData);
					goto IL_01c1;
				case 12:
					if (num2 >= characterRenderers.Length)
					{
						return;
					}
					num = 8;
					continue;
				case 2:
					characterRenderers = ctl.CharacterRenderers;
					num2 = 0;
					goto IL_00d3;
				case 1:
					if (num3 < array2.Length)
					{
						num = 6;
						continue;
					}
					goto IL_01c1;
				default:
					results.Clear();
					if (ctl.CharacterRenderers == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					array2 = array;
					num3 = 0;
					goto IL_00df;
				case 8:
					characterRendererData = characterRenderers[num2];
					renderer = characterRendererData?.renderer;
					break;
				case 11:
					if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_01c1;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00df;
				case 5:
					if (((Material)(material)).HasProperty((string)("_EyeExpressionEnabled")))
					{
						num = 3;
						continue;
					}
					goto IL_0191;
				case 10:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00d3;
					}
					IL_00df:
					num = 1;
					continue;
					IL_01c1:
					num = 10;
					continue;
					IL_0191:
					num = 0;
					continue;
					IL_00d3:
					num = 12;
					continue;
				}
				obj = renderer;
				num = 11;
			}
		}

		public DecalProjector GetDecal(string target)
		{
			return DecalMap.GetValueOrDefault(target);
		}

		public GameObject GetEffect(string target)
		{
			return EffectMap.GetValueOrDefault(target);
		}
	}
}
