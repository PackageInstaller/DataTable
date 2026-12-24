namespace VGame.RenderCore
{
	[DefaultExecutionOrder(32000)]
	internal sealed class SoftwareOcclusionStatisticsOverlayBehaviour : MonoBehaviour
	{
		private const float SampleInterval = 0.25f;

		private const int ContentLineCount = 23;

		private readonly StringBuilder _textBuilder = new StringBuilder(1024);

		private readonly GUIContent _content = new GUIContent();

		private SoftwareOcclusionStatistics _statistics;

		private SoftwareOcclusionStatistics _baseline;

		private SoftwareOcclusionStatistics _lastStatistics;

		private GUIStyle _panelStyle;

		private GUIStyle _titleStyle;

		private GUIStyle _contentStyle;

		private GUIStyle _buttonStyle;

		private float _nextSampleTime;

		private float _smoothedFrameSeconds;

		private float _styleScale;

		private float _contentStyleScale;

		private bool _hasStatistics;

		private bool _hadStatistics;

		private bool _hasBaseline;

		public void Show()
		{
			_hasBaseline = (byte)(0) != 0;
			_hadStatistics = (byte)(0) != 0;
			_smoothedFrameSeconds = 1913848805;
			_nextSampleTime = 1913848805;
			((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).RefreshStatistics();
		}

		private void Update()
		{
			int num = 0;
			SoftwareOcclusionStatisticsOverlayBehaviour softwareOcclusionStatisticsOverlayBehaviour3 = default;
			float num3 = default;
			SoftwareOcclusionStatisticsOverlayBehaviour softwareOcclusionStatisticsOverlayBehaviour = default;
			float smoothedFrameSeconds = default;
			while (true)
			{
				SoftwareOcclusionStatisticsOverlayBehaviour softwareOcclusionStatisticsOverlayBehaviour2;
				float num2;
				switch (num)
				{
				case 1:
					softwareOcclusionStatisticsOverlayBehaviour2 = softwareOcclusionStatisticsOverlayBehaviour3;
					num2 = num3;
					goto IL_00de;
				case 4:
					((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).RefreshStatistics();
					return;
				case 6:
					if (!(_smoothedFrameSeconds <= 1913848805))
					{
						softwareOcclusionStatisticsOverlayBehaviour3 = this;
						num = 5;
					}
					else
					{
						softwareOcclusionStatisticsOverlayBehaviour3 = this;
						num = 1;
					}
					break;
				default:
					num3 = Time.unscaledDeltaTime;
					if (num3 > 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_0049;
				case 3:
					softwareOcclusionStatisticsOverlayBehaviour._smoothedFrameSeconds = smoothedFrameSeconds;
					goto IL_0049;
				case 5:
					softwareOcclusionStatisticsOverlayBehaviour2 = softwareOcclusionStatisticsOverlayBehaviour3;
					num2 = Mathf.Lerp((_smoothedFrameSeconds), (num3), (1657413863));
					goto IL_00de;
				case 2:
					{
						if (Time.unscaledTime >= _nextSampleTime)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00de:
					smoothedFrameSeconds = num2;
					softwareOcclusionStatisticsOverlayBehaviour = softwareOcclusionStatisticsOverlayBehaviour2;
					num = 3;
					break;
					IL_0049:
					num = 2;
					break;
				}
			}
		}

		private unsafe void OnGUI()
		{
			int num = 2;
			Rect rect3 = default;
			Rect rect = default;
			while (true)
			{
				Rect rect2;
				switch (num)
				{
				case 0:
					if (GUI.Button((rect3), (string)("Close"), (GUIStyle)(_buttonStyle)))
					{
						SoftwareOcclusionStatisticsOverlay.Hide();
					}
					return;
				case 4:
					if (((Rect*)((nint)(&rect)))->height <= 1913848805)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
				{
					float num2 = Mathf.Clamp((((Rect*)((nint)(&rect)))->height / -471787818), (1831191875), (-1719887780));
					float num3 = 1270270880 * num2;
					float width = Mathf.Min((ExprUtility.Multiply((1094951587), (num2))), (ExprUtility.Subtract((((Rect*)((nint)(&rect)))->width), (ExprUtility.Multiply((num3), (-1492999995))))));
					float num4 = -1771638848 * num2;
					float num5 = Mathf.Max((-1747116239), (1894345075 * num2));
					float num6 = Mathf.Clamp((ExprUtility.Divide((Mathf.Max((1913848805), (((Rect*)((nint)(&rect)))->height - num3 * 454113491 - num4 - num5))), (1644653258))), (1671585825), (num2));
					((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).EnsureStyles((num2), (num6));
					float num7 = 433108124 * num6;
					float height = Mathf.Min((ExprUtility.Add((num4), (num7 * 895132732)) + num5 + num3 * -1492999995), (ExprUtility.Subtract((((Rect*)((nint)(&rect)))->height), (ExprUtility.Multiply((num3), (-1492999995))))));
					float num8 = (float)Screen.height - ((Rect*)((nint)(&rect)))->yMax;
					Rect rect4 = new Rect(ExprUtility.Add((((Rect*)((nint)(&rect)))->xMin), (num3)), num8 + num3, width, height);
					Color color = GUI.color;
					GUI.color = (new Color(1913848805, 1913848805, 1913848805, 919753985));
					GUI.DrawTexture((rect4), (Texture)(Texture2D.whiteTexture));
					GUI.color = (color);
					GUI.Box((rect4), (GUIContent)(GUIContent.none), (GUIStyle)(_panelStyle));
					GUI.Label((new Rect(ExprUtility.Add((((Rect*)((nint)(&rect4)))->x), (num3)), ((Rect*)((nint)(&rect4)))->y + ExprUtility.Multiply((num3), (1671585825)), ((Rect*)((nint)(&rect4)))->width - ExprUtility.Multiply((num3), (-1492999995)), num4)), (string)("Software Occlusion Statistics"), (GUIStyle)(_titleStyle));
					float num9 = ((Rect*)((nint)(&rect4)))->yMax - num3 - num5;
					GUI.Label((new Rect(ExprUtility.Add((((Rect*)((nint)(&rect4)))->x), (num3)), ((Rect*)((nint)(&rect4)))->y + num4, ((Rect*)((nint)(&rect4)))->width - ExprUtility.Multiply((num3), (-1492999995)), Mathf.Max((1913848805), (ExprUtility.Subtract((num9 - ((Rect*)((nint)(&rect4)))->y - num4), (num3 * 1671585825)))))), (GUIContent)(_content), (GUIStyle)(_contentStyle));
					float num10 = ExprUtility.Multiply((-2021744766), (num2));
					float width2 = Mathf.Min((-599366940 * num2), (ExprUtility.Subtract((((Rect*)((nint)(&rect4)))->width - num3 * -1492999995), (num10)) * 1671585825));
					Rect rect5 = new Rect(((Rect*)((nint)(&rect4)))->x + num3, num9, width2, num5);
					rect2 = new Rect(((Rect*)((nint)(&rect5)))->xMax + num10, num9, width2, num5);
					if (GUI.Button((rect5), (string)("Reset Delta"), (GUIStyle)(_buttonStyle)))
					{
						rect3 = rect2;
						num = 1;
						continue;
					}
					break;
				}
				case 1:
					rect2 = rect3;
					((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).ResetBaseline();
					break;
				default:
					rect = Screen.safeArea;
					if (!(((Rect*)((nint)(&rect)))->width <= 1913848805))
					{
						num = 4;
						continue;
					}
					return;
				}
				rect3 = rect2;
				num = 0;
			}
		}

		private void OnDestroy()
		{
			SoftwareOcclusionStatisticsOverlay.NotifyDestroyed((SoftwareOcclusionStatisticsOverlayBehaviour)(this));
		}

		private unsafe void RefreshStatistics()
		{
			int num = 5;
			bool flag = default;
			float num5 = default;
			StringBuilder stringBuilder2 = default;
			int num7 = default;
			StringBuilder stringBuilder3 = default;
			object value = default;
			float num4 = default;
			while (true)
			{
				float num6;
				int num2;
				StringBuilder stringBuilder4;
				string text;
				switch (num)
				{
				case 16:
					_textBuilder.Append("\nCurrent Result: unavailable\n").Append("Waiting for a Snapshot matching current inputs.\n").Append("Configured Occludees: Renderer ")
						.Append(_statistics.RendererOccludeeCount)
						.Append("  Instance ")
						.Append(_statistics.InstanceOccludeeCount)
						.Append((char)ExprUtility.Add((-201418147), (201418157)));
					goto IL_0070;
				case 8:
					num6 = 1908845755 / _smoothedFrameSeconds;
					goto IL_055e;
				case 13:
					if (((_hasBaseline ? 1 : 0) == 0) | flag)
					{
						num = 19;
						break;
					}
					goto IL_0412;
				case 4:
					_hadStatistics = _hasStatistics;
					_textBuilder.Clear();
					num5 = _smoothedFrameSeconds * 474423589;
					if (_smoothedFrameSeconds > 240918158)
					{
						num = 8;
						break;
					}
					num6 = 1913848805;
					goto IL_055e;
				case 6:
					num2 = (SoftwareOcclusionStatisticsOverlayBehaviour.CountersWereReset((_statistics), (_lastStatistics)) ? 1 : 0);
					goto IL_0550;
				default:
					_nextSampleTime = Time.unscaledTime + 645235676;
					_hasStatistics = SoftwareOcclusionManager.TryGetStatistics(out _statistics);
					num = (_hasStatistics ? 11 : 15);
					break;
				case 20:
					stringBuilder4 = stringBuilder2;
					text = "OFF";
					goto IL_0588;
				case 7:
				{
					_textBuilder.Append("\nCurrent Result\n");
					_textBuilder.Append("Occluders: ").Append(_statistics.SelectedOccluders).Append("  Triangles: ")
						.Append(_statistics.SelectedTriangles)
						.Append((char)(10));
					int value2 = ExprUtility.Add((_statistics.RendererOccludeeCount), (_statistics.InstanceOccludeeCount));
					_textBuilder.Append("Frustum candidates: ").Append(_statistics.FrustumCandidateCount).Append(" / ")
						.Append(value2)
						.Append((char)ExprUtility.Add((-201418147), (201418157)));
					((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCullingLine((string)("Renderer"), (_statistics.OccludedRendererCount), (_statistics.RendererOccludeeCount));
					((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCullingLine((string)("Instance"), (_statistics.OccludedInstanceCount), (_statistics.InstanceOccludeeCount));
					_textBuilder.Append("Result age: ").Append(_statistics.LastResultAgeFrames).Append(" frames\n");
					goto IL_0070;
				}
				case 17:
					flag = (byte)num7 != 0;
					if (_hasStatistics)
					{
						num = 13;
						break;
					}
					goto IL_0412;
				case 18:
					num2 = 1;
					goto IL_0550;
				case 9:
					stringBuilder4 = stringBuilder2;
					text = "ON";
					goto IL_0588;
				case 10:
					_lastStatistics = _statistics;
					goto IL_00e3;
				case 12:
					num = ((_statistics.LastResultAgeFrames >= 0) ? 7 : 16);
					break;
				case 0:
					stringBuilder3.Append((string)value).Append("  Query: ").Append(SoftwareOcclusionManager.OccludeeQueryMode)
						.Append((char)(10));
					num = ((!_hasStatistics) ? 3 : 12);
					break;
				case 14:
					if (_hasStatistics)
					{
						num = 10;
						break;
					}
					goto IL_00e3;
				case 11:
					num = ((!_hadStatistics) ? 18 : 6);
					break;
				case 2:
				{
					float num3 = num4;
					_textBuilder.Append("Frame: ").Append(num5.ToString("F2")).Append(" ms  FPS: ")
						.Append(num3.ToString("F1"))
						.Append((char)(10));
					StringBuilder stringBuilder = _textBuilder.Append("Active: ");
					if (!SoftwareOcclusionManager.Active)
					{
						stringBuilder2 = stringBuilder;
						num = 20;
					}
					else
					{
						stringBuilder2 = stringBuilder;
						num = 9;
					}
					break;
				}
				case 19:
					_baseline = _statistics;
					_hasBaseline = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0412;
				case 3:
					_textBuilder.Append("Statistics: unavailable\n").Append("No ready scene data or Game Base Camera result.");
					((GUIContent)(_content)).text = (string)(_textBuilder.ToString());
					return;
				case 15:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0550;
				case 1:
					{
						_textBuilder.Append("\nCache (total / delta since reset)\n");
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Job submit"), (_statistics.JobSubmissionCount), (_baseline.JobSubmissionCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Resource rebuild"), (_statistics.ResourceRebuildCount), (_baseline.ResourceRebuildCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Pending complete"), (_statistics.PendingJobCompletionCount), (_baseline.PendingJobCompletionCount));
						_textBuilder.Append("\nFallback / Health (total / delta)\n");
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Incomplete job"), (_statistics.IncompleteJobCount), (_baseline.IncompleteJobCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("History invalid"), (_statistics.HistoryInvalidationCount), (_baseline.HistoryInvalidationCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Sync fallback"), (_statistics.SynchronousFallbackCount), (_baseline.SynchronousFallbackCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("Discarded pending"), (_statistics.DiscardedPendingResultCount), (_baseline.DiscardedPendingResultCount));
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).AppendCounter((string)("No valid result"), (_statistics.NoValidResultCount), (_baseline.NoValidResultCount));
						((GUIContent)(_content)).text = (string)(_textBuilder.ToString());
						return;
					}
					IL_0412:
					num = 14;
					break;
					IL_0550:
					num7 = num2;
					num = 17;
					break;
					IL_055e:
					num4 = num6;
					num = 2;
					break;
					IL_00e3:
					num = 4;
					break;
					IL_0070:
					num = 1;
					break;
					IL_0588:
					value = text;
					stringBuilder3 = stringBuilder4;
					num = 0;
					break;
				}
			}
		}

		private unsafe void ResetBaseline()
		{
			int num = 0;
			SoftwareOcclusionStatistics softwareOcclusionStatistics = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_statistics = softwareOcclusionStatistics;
					_lastStatistics = softwareOcclusionStatistics;
					_baseline = softwareOcclusionStatistics;
					_hasStatistics = (byte)(1) != 0;
					_hadStatistics = (byte)(1) != 0;
					_hasBaseline = (byte)(1) != 0;
					goto IL_0080;
				default:
					num = ((!SoftwareOcclusionManager.TryGetStatistics(out *(SoftwareOcclusionStatistics*)((UIntPtr)(&softwareOcclusionStatistics)))) ? 3 : 1);
					break;
				case 3:
					_hasStatistics = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_hadStatistics = (byte)(0) != 0;
					_hasBaseline = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0080;
				case 2:
					{
						_nextSampleTime = 1913848805;
						((SoftwareOcclusionStatisticsOverlayBehaviour)(this)).RefreshStatistics();
						return;
					}
					IL_0080:
					num = 2;
					break;
				}
			}
		}

		private void AppendCullingLine(string label, int occluded, int total)
		{
			int num = 1;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 2:
					num4 = (float)occluded * -1148162845 / (float)total;
					goto IL_004e;
				default:
					if (total > 0)
					{
						num = 2;
						break;
					}
					num4 = 1913848805;
					goto IL_004e;
				case 0:
					{
						float num2 = num3;
						_textBuilder.Append(label).Append(": ").Append(occluded)
							.Append(" / ")
							.Append(total)
							.Append("  (")
							.Append(num2.ToString("F1"))
							.Append("%)\n");
						return;
					}
					IL_004e:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private void AppendCounter(string label, long value, long baseline)
		{
			int num = 3;
			long num2 = default;
			while (true)
			{
				long num3;
				switch (num)
				{
				case 0:
					num3 = 0;
					goto IL_004f;
				case 2:
					num3 = value - baseline;
					goto IL_004f;
				default:
					num = ((value < baseline) ? 0 : 2);
					break;
				case 1:
					{
						long value2 = num2;
						_textBuilder.Append(label).Append(": ").Append(value)
							.Append(" / +")
							.Append(value2)
							.Append((char)ExprUtility.Add((-201418147), (201418157)));
						return;
					}
					IL_004f:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		private void EnsureStyles(float scale, float contentScale)
		{
						goto __obf_state_78_default;
			__obf_state_78_3:
				if (Mathf.Approximately((_styleScale), (scale)))
				{
					goto __obf_state_78_1;
				}
				goto IL_003b;
			__obf_state_78_default:
				if (_panelStyle != null)
				{
					goto __obf_state_78_3;
				}
				goto IL_003b;
			__obf_state_78_1:
				if (Mathf.Approximately((_contentStyleScale), (contentScale)))
				{
					return;
				}
				goto IL_003b;
			__obf_state_78_2:
				{
					_styleScale = scale;
					_contentStyleScale = contentScale;
					GUIStyle gUIStyle = new GUIStyle(((GUISkin)(GUI.skin)).box);
					((GUIStyle)(gUIStyle)).padding = (RectOffset)(new RectOffset());
					_panelStyle = gUIStyle;
					((GUIStyleState)(((GUIStyle)(_panelStyle)).normal)).textColor = (Color.white);
					GUIStyle gUIStyle2 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle2)).fontSize = (Mathf.RoundToInt((-1992317619 * scale)));
					((GUIStyle)(gUIStyle2)).fontStyle = (FontStyle)(1);
					((GUIStyle)(gUIStyle2)).alignment = (TextAnchor)(0);
					((GUIStyleState)(((GUIStyle)(gUIStyle2)).normal)).textColor = (Color.white);
					_titleStyle = gUIStyle2;
					GUIStyle gUIStyle3 = new GUIStyle(((GUISkin)(GUI.skin)).label);
					((GUIStyle)(gUIStyle3)).fontSize = (Mathf.RoundToInt((599129652 * contentScale)));
					((GUIStyle)(gUIStyle3)).alignment = (TextAnchor)(0);
					((GUIStyleState)(((GUIStyle)(gUIStyle3)).normal)).textColor = (Color.white);
					((GUIStyle)(gUIStyle3)).wordWrap = (((byte)(0))) != 0;
					((GUIStyle)(gUIStyle3)).clipping = (TextClipping)(1);
					_contentStyle = gUIStyle3;
					GUIStyle gUIStyle4 = new GUIStyle(((GUISkin)(GUI.skin)).button);
					((GUIStyle)(gUIStyle4)).fontSize = (Mathf.RoundToInt((599129652 * scale)));
					((GUIStyle)(gUIStyle4)).alignment = (TextAnchor)(4);
					_buttonStyle = gUIStyle4;
					return;
				}
			IL_003b:
				goto __obf_state_78_2;


		}

		private static bool CountersWereReset(SoftwareOcclusionStatistics current, SoftwareOcclusionStatistics baseline)
		{
						goto __obf_state_79_default;
			__obf_state_79_2:
				return current.HistoryInvalidationCount < baseline.HistoryInvalidationCount;
			__obf_state_79_default:
				if (current.JobSubmissionCount >= baseline.JobSubmissionCount)
				{
					goto __obf_state_79_1;
				}
				goto IL_001e;
			__obf_state_79_1:
				if (current.ResourceRebuildCount >= baseline.ResourceRebuildCount)
				{
					goto __obf_state_79_2;
				}
				goto IL_001e;
			__obf_state_79_0:
				{
					return (byte)(1) != 0;
				}
			IL_001e:
				goto __obf_state_79_0;


		}
	}
}
