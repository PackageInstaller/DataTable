namespace VGame.YIUI.PVPTreasureChest
{
	public sealed class PVPTreasureChestGradeVisuals : MonoBehaviour
	{
		private const string Color2Prop = "_Color2";

		private const string ColorProp = "_Color";

		private const string SequenceTexProp = "_SequenceTex";

		private const string SequenceTimeProp = "_SequenceMainTime";

		private const string SequenceColumnProp = "_SequenceMainColumn";

		private const string SequenceRowProp = "_SequenceMainRow";

		private const float ChestSpinFramesPerSecond = 15f;

		private static readonly Color FallbackGradeColor = new Color(-1340084881, -368236554, 742891590, 1908845755);

		private static readonly string[] ChestTexProps;

		private static readonly string[] ChestVecProps;

		[SerializeField]
		private Material[] chestMats;

		[SerializeField]
		private Material[] particleTintMats;

		[SerializeField]
		private Material[] particleEdgeMats;

		private Graphic _chest;

		private UnityEngine.Texture[] _gradeSequenceTex;

		private Vector2[] _gradeSequenceScale;

		private Vector2[] _gradeSequenceOffset;

		private float[] _gradeSequenceColumn;

		private float[] _gradeSequenceRow;

		private Graphic[] _particleTintTargets = Array.Empty<Graphic>();

		private Graphic[] _particleEdgeTargets = Array.Empty<Graphic>();

		public void CacheTargets()
		{
			int num = 1;
			PVPTreasureChestGradeVisuals pVPTreasureChestGradeVisuals = default;
			Graphic chest = default;
			while (true)
			{
				PVPTreasureChestGradeVisuals pVPTreasureChestGradeVisuals2;
				Graphic graphic;
				switch (num)
				{
				case 2:
					pVPTreasureChestGradeVisuals2 = pVPTreasureChestGradeVisuals;
					graphic = ((PVPTreasureChestGradeVisuals)(this)).FindGraphic((string)("VX_Page0"));
					goto IL_0057;
				default:
					pVPTreasureChestGradeVisuals2 = this;
					graphic = ((PVPTreasureChestGradeVisuals)(this)).FindGraphic((string)("VX_ChestSequence"));
					if ((object)graphic == null)
					{
						chest = graphic;
						pVPTreasureChestGradeVisuals = pVPTreasureChestGradeVisuals2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 0:
					{
						pVPTreasureChestGradeVisuals._chest = chest;
						((PVPTreasureChestGradeVisuals)(this)).CacheGradeSequences();
						((PVPTreasureChestGradeVisuals)(this)).CollectParticleTargets();
						return;
					}
					IL_0057:
					chest = graphic;
					pVPTreasureChestGradeVisuals = pVPTreasureChestGradeVisuals2;
					num = 0;
					break;
				}
			}
		}

		public void ApplyGrade(int grade01To05, bool includeOpenFx)
		{
			int num = 3;
			int num4 = default;
			Color color2 = default;
			int num2 = default;
			int num3 = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					PVPTreasureChestGradeVisuals.ApplyGraphicColor((Graphic)(_particleTintTargets[num4]), (color2));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a2;
				case 1:
					num2 = 0;
					goto IL_002c;
				case 2:
					num = ((num4 >= _particleTintTargets.Length) ? 1 : 0);
					continue;
				case 6:
					if (num2 < _particleEdgeTargets.Length)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					color2 = PVPTreasureChestGradeVisuals.ReadParticleColor((Material)(PVPTreasureChestGradeVisuals.Pick((particleTintMats), (num3))));
					color = PVPTreasureChestGradeVisuals.ReadParticleColor((Material)(PVPTreasureChestGradeVisuals.Pick((particleEdgeMats), (num3))));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a2;
				case 5:
					{
						PVPTreasureChestGradeVisuals.ApplyGraphicColor((Graphic)(_particleEdgeTargets[num2]), (color));
						num2 = ExprUtility.Add((num2), (1));
						goto IL_002c;
					}
					IL_00a2:
					num = 2;
					continue;
					IL_002c:
					num = 6;
					continue;
				}
				num3 = ExprUtility.Subtract((Mathf.Clamp((grade01To05), (ExprUtility.Xor((-2097817526), (-2097817525))), (5))), (ExprUtility.Xor((-2097817526), (-2097817525))));
				((PVPTreasureChestGradeVisuals)(this)).ApplyChestGradeTextures((num3));
				if (!includeOpenFx)
				{
					return;
				}
				num = 4;
			}
		}

		private void CacheGradeSequences()
		{
			int num = 12;
			float[] array2 = default;
			int num7 = default;
			Material material = default;
			float[] array4 = default;
			int num10 = default;
			int num4 = default;
			int num2 = default;
			float[] array6 = default;
			int num16 = default;
			float num15 = default;
			float[] array5 = default;
			int num12 = default;
			float num13 = default;
			int num3 = default;
			while (true)
			{
				float[] array;
				int num6;
				float num8;
				float[] array3;
				int num9;
				float num11;
				int num5;
				switch (num)
				{
				case 9:
					num = ((chestMats == null) ? 5 : 4);
					continue;
				case 15:
					array = array2;
					num6 = num7;
					num8 = ((Material)(material)).GetFloat((string)("_SequenceMainColumn"));
					goto IL_02ac;
				case 6:
					array3 = array4;
					num9 = num10;
					num11 = 1913848805;
					break;
				default:
					if (_gradeSequenceTex == null)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					if (num4 < num2)
					{
						num = 1;
						continue;
					}
					return;
				case 7:
				{
					array6[num16] = num15;
					float[] gradeSequenceRow = _gradeSequenceRow;
					int num17 = num4;
					if (!((Material)(material)).HasProperty((string)("_SequenceMainRow")))
					{
						num10 = num17;
						array4 = gradeSequenceRow;
						num = 6;
					}
					else
					{
						num10 = num17;
						array4 = gradeSequenceRow;
						num = 11;
					}
					continue;
				}
				case 13:
					if (((Material)(material)).HasProperty((string)("_SequenceTex")))
					{
						num = 14;
						continue;
					}
					goto IL_0226;
				case 14:
				{
					_gradeSequenceTex[num4] = ((Material)(material)).GetTexture((string)("_SequenceTex"));
					_gradeSequenceScale[num4] = ((Material)(material)).GetTextureScale((string)("_SequenceTex"));
					_gradeSequenceOffset[num4] = ((Material)(material)).GetTextureOffset((string)("_SequenceTex"));
					float[] gradeSequenceColumn = _gradeSequenceColumn;
					int num14 = num4;
					if (!((Material)(material)).HasProperty((string)("_SequenceMainColumn")))
					{
						num7 = num14;
						array2 = gradeSequenceColumn;
						num = 10;
					}
					else
					{
						num7 = num14;
						array2 = gradeSequenceColumn;
						num = 15;
					}
					continue;
				}
				case 0:
					array5[num12] = num13;
					goto IL_0226;
				case 11:
					array3 = array4;
					num9 = num10;
					num11 = ((Material)(material)).GetFloat((string)("_SequenceMainRow"));
					break;
				case 1:
					material = chestMats[num4];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					goto IL_0226;
				case 10:
					array = array2;
					num6 = num7;
					num8 = 1913848805;
					goto IL_02ac;
				case 5:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0281;
				case 4:
					num5 = chestMats.Length;
					goto IL_0281;
				case 3:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004e;
				case 8:
					{
						num2 = num3;
						_gradeSequenceTex = new UnityEngine.Texture[num2];
						_gradeSequenceScale = new Vector2[num2];
						_gradeSequenceOffset = new Vector2[num2];
						_gradeSequenceColumn = new float[num2];
						_gradeSequenceRow = new float[num2];
						num4 = 0;
						goto IL_004e;
					}
					IL_004e:
					num = 2;
					continue;
					IL_0281:
					num3 = num5;
					num = 8;
					continue;
					IL_02ac:
					num15 = num8;
					num16 = num6;
					array6 = array;
					num = 7;
					continue;
					IL_0226:
					num = 3;
					continue;
				}
				num13 = num11;
				num12 = num9;
				array5 = array3;
				num = 0;
			}
		}

		private void ApplyChestGradeTextures(int idx)
		{
			Material material = default;
			Material material2 = default;
						goto __obf_state_305_default;
			__obf_state_305_1:
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(((Graphic)(_chest)).material))
				{
					goto __obf_state_305_0;
				}
				return;
			__obf_state_305_3:
				((PVPTreasureChestGradeVisuals)(this)).CacheGradeSequences();
				material2 = PVPTreasureChestGradeVisuals.Pick((chestMats), (idx));
				((PVPTreasureChestGradeVisuals)(this)).WriteChestSequence((Material)(((Graphic)(_chest)).material), (Material)(material2), (idx));
				material = ((Graphic)(_chest)).materialForRendering;
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					goto __obf_state_305_1;
				}
				return;
			__obf_state_305_0:
				((PVPTreasureChestGradeVisuals)(this)).WriteChestSequence((Material)(material), (Material)(material2), (idx));
				return;
			__obf_state_305_default:
				if (!(UnityEngine.Object)(_chest) == (UnityEngine.Object)(null))
				{
					goto __obf_state_305_3;
				}
				return;


		}

		private void WriteChestSequence(Material dst, Material src, int idx)
		{
			int num = 0;
			int num4 = default;
			UnityEngine.Texture texture = default;
			float num2 = default;
			float num6 = default;
			int num3 = default;
			while (true)
			{
				float num5;
				switch (num)
				{
				case 14:
					((Material)(dst)).SetFloat((string)("_SequenceMainRow"), (_gradeSequenceRow[idx]));
					goto IL_03cb;
				case 17:
					if (_gradeSequenceColumn[idx] > 1913848805)
					{
						num = 23;
						break;
					}
					goto IL_02ca;
				case 13:
					num = ((num4 >= ChestTexProps.Length) ? 22 : 12);
					break;
				case 18:
					if (idx >= 0)
					{
						num = 21;
						break;
					}
					return;
				case 23:
					((Material)(dst)).SetFloat((string)("_SequenceMainColumn"), (_gradeSequenceColumn[idx]));
					goto IL_02ca;
				case 19:
					texture = _gradeSequenceTex[idx];
					if ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 16:
					num2 = num6;
					if (Mathf.Approximately((num2), (1913848805)))
					{
						num2 = 1625819369;
					}
					num = 4;
					break;
				case 9:
					num5 = ((Material)(src)).GetFloat((string)("_SequenceMainTime"));
					goto IL_0441;
				case 5:
					if (_gradeSequenceTex != null)
					{
						num = 18;
						break;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(src) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_00be;
				case 11:
					if (num3 >= ChestVecProps.Length)
					{
						goto IL_00be;
					}
					num = 8;
					break;
				case 22:
					num3 = 0;
					goto IL_02be;
				default:
					if (!(UnityEngine.Object)(dst) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 24:
					if (!((Material)(src)).HasProperty((string)("_SequenceMainTime")))
					{
						goto IL_03d7;
					}
					num = 9;
					break;
				case 10:
					if (!((Material)(dst)).HasProperty((string)("_SequenceMainTime")))
					{
						return;
					}
					num = 2;
					break;
				case 6:
					if (((Material)(dst)).HasProperty((string)("_SequenceTex")))
					{
						num = 5;
						break;
					}
					return;
				case 12:
					PVPTreasureChestGradeVisuals.CopyTexture((Material)(src), (Material)(dst), (string)(ChestTexProps[num4]));
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0077;
				case 2:
					if ((UnityEngine.Object)(src) != (UnityEngine.Object)(null))
					{
						num = 24;
						break;
					}
					goto IL_03d7;
				case 21:
					if (idx < _gradeSequenceTex.Length)
					{
						num = 19;
						break;
					}
					return;
				case 1:
					((Material)(dst)).SetTexture((string)("_SequenceTex"), (UnityEngine.Texture)(texture));
					((Material)(dst)).SetTextureScale((string)("_SequenceTex"), (_gradeSequenceScale[idx]));
					((Material)(dst)).SetTextureOffset((string)("_SequenceTex"), (_gradeSequenceOffset[idx]));
					if (((Material)(dst)).HasProperty((string)("_SequenceMainColumn")))
					{
						num = 17;
						break;
					}
					goto IL_02ca;
				case 20:
					if (_gradeSequenceRow[idx] > 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_03cb;
				case 15:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0077;
				case 7:
					if (((Material)(dst)).HasProperty((string)("_SequenceMainRow")))
					{
						num = 20;
						break;
					}
					goto IL_03cb;
				case 8:
					PVPTreasureChestGradeVisuals.CopyVector((Material)(src), (Material)(dst), (string)(ChestVecProps[num3]));
					num3 += 1;
					goto IL_02be;
				case 4:
					{
						((Material)(dst)).SetFloat((string)("_SequenceMainTime"), (num2));
						return;
					}
					IL_0441:
					num6 = num5;
					num = 16;
					break;
					IL_0077:
					num = 13;
					break;
					IL_02ca:
					num = 7;
					break;
					IL_03d7:
					num5 = 1913848805;
					goto IL_0441;
					IL_02be:
					num = 11;
					break;
					IL_03cb:
					num = 10;
					break;
					IL_00be:
					num = 6;
					break;
				}
			}
		}

		private static void CopyTexture(Material src, Material dst, string prop)
		{
						goto __obf_state_306_default;
			__obf_state_306_1:
				if (!((Material)(dst)).HasProperty((string)(prop)))
				{
					return;
				}
				goto __obf_state_306_2;
			__obf_state_306_default:
				if (!((Material)(src)).HasProperty((string)(prop)))
				{
					return;
				}
				goto __obf_state_306_1;
			__obf_state_306_2:
				((Material)(dst)).SetTexture((string)(prop), (UnityEngine.Texture)(((Material)(src)).GetTexture((string)(prop))));
				((Material)(dst)).SetTextureScale((string)(prop), (((Material)(src)).GetTextureScale((string)(prop))));
				((Material)(dst)).SetTextureOffset((string)(prop), (((Material)(src)).GetTextureOffset((string)(prop))));
				return;


		}

		private static void CopyVector(Material src, Material dst, string prop)
		{
						goto __obf_state_307_default;
			__obf_state_307_default:
				if (((Material)(src)).HasProperty((string)(prop)))
				{
					goto __obf_state_307_1;
				}
				return;
			__obf_state_307_1:
				if (!((Material)(dst)).HasProperty((string)(prop)))
				{
					return;
				}
				goto __obf_state_307_0;
			__obf_state_307_0:
				((Material)(dst)).SetVector((string)(prop), (((Material)(src)).GetVector((string)(prop))));
				return;


		}

		private static Color ReadParticleColor(Material mat)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Material)(mat)).HasProperty((string)("_Color2")))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					return ((Material)(mat)).GetColor((string)("_Color"));
				case 3:
					if (((Material)(mat)).HasProperty((string)("_Color")))
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				default:
					if ((UnityEngine.Object)(mat) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0040;
				case 1:
					if ((UnityEngine.Object)(mat) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						return ((Material)(mat)).GetColor((string)("_Color2"));
					}
					IL_0040:
					num = 1;
					continue;
				}
				break;
			}
			return FallbackGradeColor;
		}

		private void CollectParticleTargets()
		{
			Transform transform = PVPTreasureChestGradeVisuals.FindDeep((Transform)(((UnityEngine.Component)(this)).transform), (string)("VX_Expansion"));
			List<Graphic> list = new List<Graphic>(64);
			List<Graphic> list2 = new List<Graphic>(64);
			PVPTreasureChestGradeVisuals.CollectOpeningPixels((Transform)(transform), (List<Graphic>)(list), (List<Graphic>)(list2));
			_particleTintTargets = list.ToArray();
			_particleEdgeTargets = list2.ToArray();
		}

		private static void CollectOpeningPixels(Transform root, List<Graphic> tint, List<Graphic> edge)
		{
			int num = 3;
			Graphic[] array = default;
			int num2 = default;
			Graphic graphic = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					array = ((UnityEngine.Component)(root)).GetComponentsInChildren<Graphic>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = 0;
					goto IL_011c;
				case 4:
					graphic = array[num2];
					if (!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00ba;
				case 8:
					num = (PVPTreasureChestGradeVisuals.AssignedMatName((Graphic)(graphic)).Contains("ParticleEdge") ? 7 : 5);
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011c;
				case 5:
					tint.Add(graphic);
					goto IL_00ba;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					edge.Add(graphic);
					goto IL_00ba;
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 6:
					{
						if (((UnityEngine.Object)(((UnityEngine.Component)(graphic)).transform)).name.StartsWith("VX_OpeningPixel"))
						{
							num = 8;
							break;
						}
						goto IL_00ba;
					}
					IL_011c:
					num = 0;
					break;
					IL_00ba:
					num = 1;
					break;
				}
			}
		}

		private static string AssignedMatName(Graphic graphic)
		{
			int num = 0;
			Material material = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((Graphic)(graphic)).material;
					goto IL_006e;
				default:
					if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					obj2 = null;
					goto IL_006e;
				case 2:
					material = (Material)obj;
					if (!(UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						return string.Empty;
					}
					num = 3;
					break;
				case 3:
					{
						return ((UnityEngine.Object)(material)).name;
					}
					IL_006e:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static void ApplyGraphicColor(Graphic graphic, Color color)
		{
			Material material = default;
						goto __obf_state_308_default;
			__obf_state_308_1:
				material = ((Graphic)(graphic)).material;
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_308_0;
			__obf_state_308_2:
				material = UnityEngine.Object.Instantiate((Material)(material));
				((Graphic)(graphic)).material = (Material)(material);
				goto IL_003e;
			__obf_state_308_default:
				if ((UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_308_1;
			__obf_state_308_0:
				if (!((UnityEngine.Object)(material)).name.Contains("(Instance)"))
				{
					goto __obf_state_308_2;
				}
				goto IL_003e;
			__obf_state_308_4:
				{
					PVPTreasureChestGradeVisuals.WriteGradeColor((Material)(material), (color));
					return;
				}
			IL_003e:
				goto __obf_state_308_4;


		}

		private static void WriteGradeColor(Material mat, Color color)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Material)(mat)).SetColor((string)("_Color"), (color));
					return;
				case 0:
					num = (((Material)(mat)).HasProperty((string)("_Color")) ? 2 : 3);
					break;
				case 3:
					if (((Material)(mat)).HasProperty((string)("_Color2")))
					{
						num = 1;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((Material)(mat)).SetColor((string)("_Color2"), (color));
					return;
				}
			}
		}

		private Graphic FindGraphic(string nodeName)
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = PVPTreasureChestGradeVisuals.FindDeep((Transform)(((UnityEngine.Component)(this)).transform), (string)(nodeName));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((UnityEngine.Component)(transform)).GetComponent<Graphic>();
				}
				num = 1;
			}
		}

		private static Transform FindDeep(Transform root, string nodeName)
		{
			int num2 = default;
						goto __obf_state_309_default;
			__obf_state_309_default:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_309_1;
			__obf_state_309_2:
				{
					Transform transform = PVPTreasureChestGradeVisuals.FindDeep((Transform)(((Transform)(root)).GetChild((num2))), (string)(nodeName));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_309_4;
					}
					return transform;
				}
			__obf_state_309_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00e4;
			__obf_state_309_1:
				if (((UnityEngine.Object)(root)).name == nodeName)
				{
					return root;
				}
				goto __obf_state_309_5;
			__obf_state_309_5:
				num2 = 0;
				goto IL_00e4;
			__obf_state_309_0:
				{
					if (num2 < ((Transform)(root)).childCount)
					{
						goto __obf_state_309_2;
					}
					return null;
				}
			IL_00e4:
				goto __obf_state_309_0;


		}

		private static Material Pick(Material[] mats, int idx)
		{
			if (mats != null)
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return mats[num2];
					case 8:
						if (num2 >= 0)
						{
							num = 5;
							continue;
						}
						return null;
					case 6:
						return mats[idx];
					case 4:
						num2 -= 1;
						goto IL_00c0;
					case 5:
						num = ((UnityEngine.Object)(mats[num2]) != (UnityEngine.Object)(null) ? 1 : 4);
						continue;
					case 7:
						if (idx < mats.Length)
						{
							num = 9;
							continue;
						}
						goto IL_0101;
					case 3:
						num2 = ExprUtility.Subtract((mats.Length), (1));
						goto IL_00c0;
					case 2:
						if (idx >= 0)
						{
							num = 7;
							continue;
						}
						goto IL_0101;
					case 9:
						{
							if ((UnityEngine.Object)(mats[idx]) != (UnityEngine.Object)(null))
							{
								num = 6;
								continue;
							}
							goto IL_0101;
						}
						IL_00c0:
						num = 8;
						continue;
						IL_0101:
						num = 3;
						continue;
					}
					if (mats.Length != 0)
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return null;
		}

		static PVPTreasureChestGradeVisuals()
		{
			string[] array = new string[3];
			array[0] = "_ChestLoop";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "_ChestOpen0";
			array[2] = "_ChestOpen1";
			ChestTexProps = array;
			string[] array2 = new string[6];
			array2[0] = "_ChestLoopRect";
			array2[ExprUtility.Xor((-2097817526), (-2097817525))] = "_ChestLoopGrid";
			array2[2] = "_ChestOpenRect0";
			array2[3] = "_ChestOpenRect1";
			array2[ExprUtility.Add((2018297415), (-2018297411))] = "_ChestOpenGrid0";
			array2[5] = "_ChestOpenGrid1";
			ChestVecProps = array2;
		}
	}
}
