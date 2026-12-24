namespace VGame.Mono.FacialExpression
{
	public class ActiveExpression
	{
		private readonly StyleExpressionData _data;

		private readonly ExpressionController _ctrl;

		private float _weight;

		private readonly string _characterPrefabPath;

		private DecalModule _decalModule;

		private readonly List<DecalProjector> _currentDecals = new List<DecalProjector>();

		private readonly Dictionary<string, float> _defaultBlendShapes = new Dictionary<string, float>();

		private readonly List<GameObject> _currentEffects = new List<GameObject>();

		private bool _isCleanedUp;

		public ActiveExpression(ExpressionController ctrl, StyleExpressionData data, string characterPrefabPath = null)
		{
			_data = data;
			_ctrl = ctrl;
			_characterPrefabPath = characterPrefabPath;
			((ActiveExpression)(this)).OnInit();
		}

		private void OnInit()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_data.enableEffect)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					if (_data.enableMaterial)
					{
						num = 3;
						continue;
					}
					goto IL_0031;
				case 1:
					_decalModule = new DecalModule();
					((DecalModule)(_decalModule)).Init((DecalSettings)(_data.decal), (ExpressionController)(_ctrl), (List<DecalProjector>)(_currentDecals), (Dictionary<string, float>)(_defaultBlendShapes));
					break;
				case 0:
					EyeExpressionModule.Init((EyeExpressionSettings)(_data.eyeExpression), (ExpressionController)(_ctrl), (string)(_characterPrefabPath));
					goto IL_0141;
				default:
					if (_data.enableDecal)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					EffectModule.Init((EffectSettings)(_data.effect), (ExpressionController)(_ctrl), (List<GameObject>)(_currentEffects));
					return;
				case 6:
					if (_data.enableEyeExpression)
					{
						num = 0;
						continue;
					}
					goto IL_0141;
				case 3:
					{
						MaterialModule.Init((MaterialSettings)(_data.material), (ExpressionController)(_ctrl));
						goto IL_0031;
					}
					IL_0031:
					num = 6;
					continue;
					IL_0141:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		internal void SetEyeDecalsActive(bool active)
		{
			int num = 1;
			DecalModule decalModule = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((DecalModule)(decalModule)).SetEyeDecalsActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				DecalModule decalModule2 = _decalModule;
				if (decalModule2 == null)
				{
					decalModule = decalModule2;
					num = 2;
				}
				else
				{
					decalModule = decalModule2;
					num = 0;
				}
			}
		}

		public void SetWeight(float weight)
		{
			_weight = Mathf.Clamp01((weight));
		}

		public void SetEyeExpressionSpeed(float? speed)
		{
			int num = 0;
			ExpressionController expressionController3 = default;
			float? num4 = default;
			ExpressionController expressionController = default;
			float num2 = default;
			while (true)
			{
				ExpressionController expressionController2;
				float num3;
				switch (num)
				{
				case 5:
					expressionController2 = expressionController3;
					num3 = num4.GetValueOrDefault();
					goto IL_00a3;
				case 1:
				{
					ExpressionController ctrl = _ctrl;
					num4 = speed;
					if (!num4.HasValue)
					{
						expressionController3 = ctrl;
						num = 2;
					}
					else
					{
						expressionController3 = ctrl;
						num = 5;
					}
					break;
				}
				case 3:
					if (!_data.enableEyeExpression)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!_isCleanedUp)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					expressionController2 = expressionController3;
					num3 = _data.eyeExpression.speed;
					goto IL_00a3;
				case 4:
					{
						EyeExpressionModule.SetSpeed((ExpressionController)(expressionController), (num2));
						return;
					}
					IL_00a3:
					num2 = num3;
					expressionController = expressionController2;
					num = 4;
					break;
				}
			}
		}

		public void UpdateWeight()
		{
						goto __obf_state_480_default;
			__obf_state_480_4:
				((DecalModule)(_decalModule)).Update((List<DecalProjector>)(_currentDecals), (DecalSettings)(_data.decal), (ExpressionController)(_ctrl), (_weight));
				goto IL_00b5;
			__obf_state_480_0:
				EffectModule.Update((List<GameObject>)(_currentEffects), (_weight));
				return;
			__obf_state_480_2:
				if (_decalModule != null)
				{
					goto __obf_state_480_4;
				}
				goto IL_00b5;
			__obf_state_480_default:
				if (!_isCleanedUp)
				{
					goto __obf_state_480_2;
				}
				return;
			__obf_state_480_5:
				if (_data.enableEffect)
				{
					goto __obf_state_480_0;
				}
				return;
			__obf_state_480_1:
				MaterialModule.Update((ExpressionController)(_ctrl), (_weight));
				goto IL_00aa;
			__obf_state_480_6:
				{
					if (_data.enableMaterial)
					{
						goto __obf_state_480_1;
					}
					goto IL_00aa;
				}
			IL_00b5:
				goto __obf_state_480_6;
			IL_00aa:
				goto __obf_state_480_5;


		}

		public void CleanUp()
		{
						goto __obf_state_481_default;
			__obf_state_481_1:
				if (_data.enableEyeExpression)
				{
					goto __obf_state_481_7;
				}
				goto IL_00d9;
			__obf_state_481_3:
				if (_data.enableMaterial)
				{
					goto __obf_state_481_5;
				}
				goto IL_0168;
			__obf_state_481_0:
				((DecalModule)(_decalModule)).CleanUp((ExpressionController)(_ctrl), (List<DecalProjector>)(_currentDecals), (Dictionary<string, float>)(_defaultBlendShapes));
				_decalModule = null;
				_currentDecals.Clear();
				_defaultBlendShapes.Clear();
				goto IL_015d;
			__obf_state_481_default:
				if (!_isCleanedUp)
				{
					goto __obf_state_481_6;
				}
				return;
			__obf_state_481_4:
				if (_data.enableEffect)
				{
					goto __obf_state_481_2;
				}
				return;
			__obf_state_481_6:
				_isCleanedUp = (byte)(1) != 0;
				if (_decalModule != null)
				{
					goto __obf_state_481_0;
				}
				goto IL_015d;
			__obf_state_481_5:
				MaterialModule.CleanUp((ExpressionController)(_ctrl));
				goto IL_0168;
			__obf_state_481_2:
				EffectModule.CleanUp((List<GameObject>)(_currentEffects));
				_currentEffects.Clear();
				return;
			__obf_state_481_7:
				{
					EyeExpressionModule.CleanUp((ExpressionController)(_ctrl));
					goto IL_00d9;
				}
			IL_00d9:
				goto __obf_state_481_4;
			IL_0168:
				goto __obf_state_481_1;
			IL_015d:
				goto __obf_state_481_3;


		}
	}
}
