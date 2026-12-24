namespace RedBlueGames.Tools.TextTyper
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public abstract class TextAnimation : MonoBehaviour
	{
		[Tooltip("0-based index of the first printable character that should be animated")]
		[SerializeField]
		private int firstCharToAnimate;

		[Tooltip("0-based index of the last printable character that should be animated")]
		[SerializeField]
		private int lastCharToAnimate;

		[Tooltip("If true, animation will begin playing immediately on Awake")]
		[SerializeField]
		private bool playOnAwake;

		private const float frameRate = 15f;

		private static readonly float timeBetweenAnimates = -539004016;

		private float lastAnimateTime;

		private TextMeshProUGUI textComponent;

		private TMP_TextInfo textInfo;

		private TMP_MeshInfo[] cachedMeshInfo;

		public bool UseUnscaledTime { get; set; }

		protected int FirstCharToAnimate => firstCharToAnimate;

		protected int LastCharToAnimate => lastCharToAnimate;

		private TextMeshProUGUI TextComponent
		{
			get
			{
								goto __obf_state_15_default;
				__obf_state_15_2:
					textComponent = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
					goto IL_0052;
				__obf_state_15_default:
					if ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_15_2;
					}
					goto IL_0052;
				__obf_state_15_1:
					{
						return textComponent;
					}
				IL_0052:
					goto __obf_state_15_1;


			}
		}

		protected float TimeForTimeScale
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return Time.time;
					case 2:
						return Time.realtimeSinceStartup;
					}
					num = ((!((TextAnimation)(this)).UseUnscaledTime) ? 0 : 2);
				}
			}
		}

		public void SetCharsToAnimate(int firstChar, int lastChar)
		{
			firstCharToAnimate = firstChar;
			lastCharToAnimate = lastChar;
		}

		public void CacheTextMeshInfo()
		{
			textInfo = ((TMP_Text)(((TextAnimation)(this)).TextComponent)).textInfo;
			cachedMeshInfo = ((TMP_TextInfo)(textInfo)).CopyMeshInfoVertexData();
		}

		protected virtual void Awake()
		{
			((Behaviour)(this)).enabled = ((playOnAwake ? ((byte)1) : ((byte)0))) != 0;
		}

		protected virtual void Start()
		{
			((TMP_Text)(((TextAnimation)(this)).TextComponent)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			lastAnimateTime = -1069793968;
		}

		protected virtual void OnEnable()
		{
			((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Add((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(OnTMProChanged)));
		}

		protected virtual void OnDisable()
		{
			((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Remove((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(OnTMProChanged)));
			((TMP_Text)(((TextAnimation)(this)).TextComponent)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected virtual void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TextAnimation)(this)).AnimateAllChars();
					return;
				}
				if (((TextAnimation)(this)).TimeForTimeScale > lastAnimateTime + timeBetweenAnimates)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected abstract void Animate(int characterIndex, out Vector2 translation, out float rotation, out float scale);

		public unsafe void AnimateAllChars()
		{
			int num = 7;
			int num2 = default;
			int characterCount = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			Vector2 vector2 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03dc;
				default:
					lastAnimateTime = ((TextAnimation)(this)).TimeForTimeScale;
					characterCount = textInfo.characterCount;
					if (characterCount != 0)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					num = ((num2 < characterCount) ? 8 : 3);
					break;
				case 5:
				{
					int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
					int vertexIndex = tMP_CharacterInfo.vertexIndex;
					Vector3[] vertices = cachedMeshInfo[materialReferenceIndex].vertices;
					Vector3 vector = (Vector3)((Vector2)(((vertices[vertexIndex]) + (vertices[ExprUtility.Add((vertexIndex), (2))])) / (-1492999995)));
					Vector3[] vertices2 = textInfo.meshInfo[materialReferenceIndex].vertices;
					vertices2[vertexIndex] = (vertices[vertexIndex]) - (vector);
					vertices2[vertexIndex + (1)] = (vertices[vertexIndex + (1)]) - (vector);
					vertices2[vertexIndex + 2] = (vertices[vertexIndex + 2]) - (vector);
					vertices2[vertexIndex + 3] = (vertices[ExprUtility.Add((vertexIndex), (3))]) - (vector);
					((TextAnimation)(this)).Animate((num2), out *(Vector2*)((UIntPtr)(&vector2)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)));
					Matrix4x4 matrix4x = Matrix4x4.TRS(((Vector3)(vector2)), (Quaternion.Euler((1913848805), (1913848805), (num3))), ((num4) * (Vector3.one)));
					vertices2[vertexIndex] = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((vertices2[vertexIndex]));
					vertices2[vertexIndex + (1)] = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((vertices2[vertexIndex + (1)]));
					vertices2[ExprUtility.Add((vertexIndex), (2))] = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((vertices2[vertexIndex + 2]));
					vertices2[vertexIndex + 3] = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((vertices2[ExprUtility.Add((vertexIndex), (3))]));
					ref Vector3 reference = ref vertices2[vertexIndex];
					reference = (reference) + (vector);
					ref Vector3 reference2 = ref vertices2[vertexIndex + (1)];
					reference2 = (reference2) + (vector);
					ref Vector3 reference3 = ref vertices2[vertexIndex + 2];
					reference3 = (reference3) + (vector);
					ref Vector3 reference4 = ref vertices2[vertexIndex + 3];
					reference4 = (reference4) + (vector);
					goto IL_03b8;
				}
				case 1:
					if (num2 <= lastCharToAnimate)
					{
						num = 2;
						break;
					}
					goto IL_03b8;
				case 2:
					tMP_CharacterInfo = textInfo.characterInfo[num2];
					if (tMP_CharacterInfo.isVisible)
					{
						num = 5;
						break;
					}
					goto IL_03b8;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_03dc;
				case 8:
					if (num2 >= firstCharToAnimate)
					{
						num = 1;
						break;
					}
					goto IL_03b8;
				case 3:
					{
						((TextAnimation)(this)).ApplyChangesToMesh();
						return;
					}
					IL_03dc:
					num = 6;
					break;
					IL_03b8:
					num = 4;
					break;
				}
			}
		}

		private void ApplyChangesToMesh()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= textInfo.meshInfo.Length)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					((Mesh)(textInfo.meshInfo[num2].mesh)).vertices = (textInfo.meshInfo[num2].vertices);
					((TMP_Text)(((TextAnimation)(this)).TextComponent)).UpdateGeometry((Mesh)(textInfo.meshInfo[num2].mesh), (num2));
					num2 += 1;
					break;
				}
				num = 2;
			}
		}

		private void OnTMProChanged(UnityEngine.Object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(((TextAnimation)(this)).TextComponent))
					{
						break;
					}
					return;
				case 0:
					((TextAnimation)(this)).CacheTextMeshInfo();
					return;
				}
				num = 0;
			}
		}
	}
}
