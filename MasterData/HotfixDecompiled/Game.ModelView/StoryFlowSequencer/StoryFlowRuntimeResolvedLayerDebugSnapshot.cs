namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRuntimeResolvedLayerDebugSnapshot
	{
		public static readonly StoryFlowRuntimeResolvedLayerDebugSnapshot[] EmptyArray = new StoryFlowRuntimeResolvedLayerDebugSnapshot[ExprUtility.Multiply((-1691519837), (0))];

		public readonly StoryFlowAnimationLayerType layerType;

		public readonly bool hasSubmission;

		public readonly bool hasPose;

		public readonly StoryFlowTrackStateKind stateKind;

		public readonly string ownerName;

		public readonly string ownerType;

		public readonly UnityEngine.Object ownerObject;

		public readonly string trackId;

		public readonly int priority;

		public readonly int submitOrder;

		public readonly float rootTime;

		public readonly int poseCount;

		public readonly int clipBindingCount;

		public readonly bool usesRealtimeSampling;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly StoryFlowFaceBlendShapeMaskProfile faceBlendShapeMaskProfile;

		public readonly AnimationClip fullFaceClearClip;

		public readonly AnimationClip faceUpperMaskClip;

		public readonly AnimationClip faceMouthMaskClip;

		public readonly AnimationClip faceBoneClearClip;

		internal unsafe static StoryFlowRuntimeResolvedLayerDebugSnapshot Create(StoryFlowResolvedAnimationLayerFrame frame, StoryFlowAnimationContext.StoredAnimationSubmission? storedSubmission)
		{
			int num = 6;
			int num66 = default;
			int num65 = default;
			int num64 = default;
			int num63 = default;
			object obj30 = default;
			object obj29 = default;
			bool hasValue = default;
			object obj9 = default;
			object obj7 = default;
			int num26 = default;
			int num24 = default;
			int num22 = default;
			int num20 = default;
			int num140 = default;
			int num139 = default;
			int num138 = default;
			int num137 = default;
			object obj80 = default;
			object obj79 = default;
			object obj78 = default;
			int num70 = default;
			int num69 = default;
			int num68 = default;
			int num67 = default;
			object obj31 = default;
			object obj12 = default;
			int num34 = default;
			int num32 = default;
			int num30 = default;
			int num28 = default;
			int num52 = default;
			int num51 = default;
			int num50 = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission = default;
			int num94 = default;
			int num93 = default;
			int num92 = default;
			int num91 = default;
			object obj43 = default;
			object obj42 = default;
			object obj41 = default;
			object obj40 = default;
			int num90 = default;
			int num89 = default;
			float num88 = default;
			int num87 = default;
			object obj5 = default;
			int num118 = default;
			int num120 = default;
			int num122 = default;
			int num124 = default;
			object obj61 = default;
			object obj63 = default;
			object obj65 = default;
			object obj67 = default;
			object obj68 = default;
			object obj69 = default;
			object obj70 = default;
			object obj71 = default;
			int num125 = default;
			int num126 = default;
			int num127 = default;
			int num128 = default;
			int num96 = default;
			int num98 = default;
			int num100 = default;
			int num102 = default;
			object obj45 = default;
			object obj47 = default;
			object obj49 = default;
			object obj51 = default;
			int num104 = default;
			int num36 = default;
			int num38 = default;
			int num40 = default;
			int num42 = default;
			object obj14 = default;
			object obj16 = default;
			object obj18 = default;
			object obj20 = default;
			int num44 = default;
			int num46 = default;
			float num48 = default;
			int num116 = default;
			int num115 = default;
			int num114 = default;
			int num113 = default;
			object obj59 = default;
			object obj58 = default;
			object obj57 = default;
			object obj56 = default;
			int num112 = default;
			int num111 = default;
			int num168 = default;
			int num166 = default;
			object obj94 = default;
			object obj92 = default;
			object obj90 = default;
			object obj88 = default;
			int num164 = default;
			int num162 = default;
			int num160 = default;
			int num158 = default;
			object obj108 = default;
			int num171 = default;
			int num173 = default;
			int num175 = default;
			int num177 = default;
			object obj97 = default;
			object obj99 = default;
			object obj101 = default;
			object obj103 = default;
			int num179 = default;
			int num181 = default;
			float num183 = default;
			int num150 = default;
			int num152 = default;
			int num154 = default;
			int num156 = default;
			int num18 = default;
			int num16 = default;
			int num14 = default;
			int num12 = default;
			int num130 = default;
			int num132 = default;
			int num134 = default;
			int num136 = default;
			object obj73 = default;
			object obj75 = default;
			object obj77 = default;
			int num61 = default;
			int num59 = default;
			int num57 = default;
			int num55 = default;
			object obj27 = default;
			object obj25 = default;
			object obj23 = default;
			object obj21 = default;
			int num53 = default;
			int num72 = default;
			int num74 = default;
			int num76 = default;
			int num78 = default;
			object obj33 = default;
			object obj35 = default;
			object obj37 = default;
			object obj39 = default;
			int num80 = default;
			int num82 = default;
			float num84 = default;
			int num86 = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission2 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			int num6 = default;
			int num7 = default;
			float num8 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				int num145;
				int num146;
				int num147;
				int num148;
				object obj83;
				object obj84;
				object obj85;
				object obj86;
				int num193;
				int num194;
				int num195;
				int num196;
				StoryFlowAnimationSubmission storyFlowAnimationSubmission3;
				int num184;
				int num185;
				int num186;
				int num187;
				object obj104;
				object obj105;
				object obj106;
				object obj107;
				int num188;
				int num189;
				float num190;
				int num191;
				int num192;
				int num19;
				int num21;
				int num23;
				int num25;
				object obj6;
				object obj8;
				object obj10;
				int num95;
				int num97;
				int num99;
				int num101;
				object obj44;
				object obj46;
				object obj48;
				object obj50;
				int num103;
				int num105;
				int num35;
				int num37;
				int num39;
				int num41;
				object obj13;
				object obj15;
				object obj17;
				object obj19;
				int num43;
				int num45;
				float num47;
				int num49;
				int num62;
				int num60;
				int num58;
				int num56;
				object obj28;
				object obj26;
				object obj24;
				object obj22;
				int num54;
				int num157;
				int num159;
				int num161;
				int num163;
				object obj87;
				object obj89;
				object obj91;
				object obj93;
				int num165;
				int num167;
				float num169;
				object obj95;
				int num11;
				int num13;
				int num15;
				int num17;
				string text;
				int num27;
				int num29;
				int num31;
				int num33;
				object obj11;
				string text2;
				switch (num)
				{
				case 15:
				{
					int num141 = num66;
					int num142 = num65;
					int num143 = num64;
					int num144 = num63;
					object obj81 = obj30;
					object obj82 = obj29;
					if (!hasValue)
					{
						obj9 = obj82;
						obj7 = obj81;
						num26 = num144;
						num24 = num143;
						num22 = num142;
						num20 = num141;
						num = 8;
					}
					else
					{
						obj9 = obj82;
						obj7 = obj81;
						num26 = num144;
						num24 = num143;
						num22 = num142;
						num20 = num141;
						num = 22;
					}
					break;
				}
				case 1:
					num145 = num140;
					num146 = num139;
					num147 = num138;
					num148 = num137;
					obj83 = obj80;
					obj84 = obj79;
					obj85 = obj78;
					obj86 = null;
					goto IL_05ea;
				case 16:
				{
					int num203 = num70;
					int num204 = num69;
					int num205 = num68;
					int num206 = num67;
					object obj113 = obj31;
					if (!hasValue)
					{
						obj12 = obj113;
						num34 = num206;
						num32 = num205;
						num30 = num204;
						num28 = num203;
						num = 20;
					}
					else
					{
						obj12 = obj113;
						num34 = num206;
						num32 = num205;
						num30 = num204;
						num28 = num203;
						num = 18;
					}
					break;
				}
				case 28:
					num193 = num52;
					num194 = num51;
					num195 = num50;
					num196 = (int)storyFlowAnimationSubmission.stateKind;
					goto IL_04d6;
				case 5:
					storyFlowAnimationSubmission3 = default;
					goto IL_04a4;
				case 23:
					num184 = num94;
					num185 = num93;
					num186 = num92;
					num187 = num91;
					obj104 = obj43;
					obj105 = obj42;
					obj106 = obj41;
					obj107 = obj40;
					num188 = num90;
					num189 = num89;
					num190 = num88;
					num191 = num87;
					num192 = frame.clipBindings.Count;
					goto IL_07ca;
				case 22:
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					obj6 = obj7;
					obj8 = obj9;
					obj10 = obj5 as UnityEngine.Object;
					goto IL_059c;
				case 3:
				{
					int num117 = num118;
					int num119 = num120;
					int num121 = num122;
					int num123 = num124;
					object obj60 = obj61;
					object obj62 = obj63;
					object obj64 = obj65;
					object obj66 = obj67;
					if (!hasValue)
					{
						obj68 = obj66;
						obj69 = obj64;
						obj70 = obj62;
						obj71 = obj60;
						num125 = num123;
						num126 = num121;
						num127 = num119;
						num128 = num117;
						num = 29;
					}
					else
					{
						obj68 = obj66;
						obj69 = obj64;
						obj70 = obj62;
						obj71 = obj60;
						num125 = num123;
						num126 = num121;
						num127 = num119;
						num128 = num117;
						num = 26;
					}
					break;
				}
				case 33:
					num95 = num96;
					num97 = num98;
					num99 = num100;
					num101 = num102;
					obj44 = obj45;
					obj46 = obj47;
					obj48 = obj49;
					obj50 = obj51;
					num103 = num104;
					num105 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0698;
				case 4:
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					obj13 = obj14;
					obj15 = obj16;
					obj17 = obj18;
					obj19 = obj20;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = frame.poseStates.Count;
					goto IL_075e;
				case 26:
					num62 = num128;
					num60 = num127;
					num58 = num126;
					num56 = num125;
					obj28 = obj71;
					obj26 = obj70;
					obj24 = obj69;
					obj22 = obj68;
					num54 = storyFlowAnimationSubmission.layerPriority;
					goto IL_063e;
				case 7:
					storyFlowAnimationSubmission3 = storedSubmission.Value.submission;
					goto IL_04a4;
				case 19:
					num95 = num96;
					num97 = num98;
					num99 = num100;
					num101 = num102;
					obj44 = obj45;
					obj46 = obj47;
					obj48 = obj49;
					obj50 = obj51;
					num103 = num104;
					num105 = storedSubmission.Value.submitOrder;
					goto IL_0698;
				case 31:
				{
					int num197 = num116;
					int num198 = num115;
					int num199 = num114;
					int num200 = num113;
					object obj109 = obj59;
					object obj110 = obj58;
					object obj111 = obj57;
					object obj112 = obj56;
					int num201 = num112;
					int num202 = num111;
					if (!hasValue)
					{
						num168 = num202;
						num166 = num201;
						obj94 = obj112;
						obj92 = obj111;
						obj90 = obj110;
						obj88 = obj109;
						num164 = num200;
						num162 = num199;
						num160 = num198;
						num158 = num197;
						num = 11;
					}
					else
					{
						num168 = num202;
						num166 = num201;
						obj94 = obj112;
						obj92 = obj111;
						obj90 = obj110;
						obj88 = obj109;
						num164 = num200;
						num162 = num199;
						num160 = num198;
						num158 = num197;
						num = 13;
					}
					break;
				}
				case 0:
					num145 = num140;
					num146 = num139;
					num147 = num138;
					num148 = num137;
					obj83 = obj80;
					obj84 = obj79;
					obj85 = obj78;
					obj86 = storyFlowAnimationSubmission.trackId;
					goto IL_05ea;
				case 29:
					num62 = num128;
					num60 = num127;
					num58 = num126;
					num56 = num125;
					obj28 = obj71;
					obj26 = obj70;
					obj24 = obj69;
					obj22 = obj68;
					num54 = 0;
					goto IL_063e;
				case 12:
					obj5 = obj108;
					num = (hasValue ? 7 : 5);
					break;
				case 11:
					num157 = num158;
					num159 = num160;
					num161 = num162;
					num163 = num164;
					obj87 = obj88;
					obj89 = obj90;
					obj91 = obj92;
					obj93 = obj94;
					num165 = num166;
					num167 = num168;
					num169 = 1913848805;
					goto IL_06f8;
				default:
					hasValue = storedSubmission.HasValue;
					if (hasValue)
					{
						num = 24;
						break;
					}
					obj95 = null;
					goto IL_0496;
				case 27:
					num193 = num52;
					num194 = num51;
					num195 = num50;
					num196 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04d6;
				case 35:
					num184 = num94;
					num185 = num93;
					num186 = num92;
					num187 = num91;
					obj104 = obj43;
					obj105 = obj42;
					obj106 = obj41;
					obj107 = obj40;
					num188 = num90;
					num189 = num89;
					num190 = num88;
					num191 = num87;
					num192 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07ca;
				case 30:
				{
					int num170 = num171;
					int num172 = num173;
					int num174 = num175;
					int num176 = num177;
					object obj96 = obj97;
					object obj98 = obj99;
					object obj100 = obj101;
					object obj102 = obj103;
					int num178 = num179;
					int num180 = num181;
					float num182 = num183;
					if (frame.poseStates == null)
					{
						num48 = num182;
						num46 = num180;
						num44 = num178;
						obj20 = obj102;
						obj18 = obj100;
						obj16 = obj98;
						obj14 = obj96;
						num42 = num176;
						num40 = num174;
						num38 = num172;
						num36 = num170;
						num = 10;
					}
					else
					{
						num48 = num182;
						num46 = num180;
						num44 = num178;
						obj20 = obj102;
						obj18 = obj100;
						obj16 = obj98;
						obj14 = obj96;
						num42 = num176;
						num40 = num174;
						num38 = num172;
						num36 = num170;
						num = 4;
					}
					break;
				}
				case 24:
					obj95 = storedSubmission.Value.owner;
					goto IL_0496;
				case 13:
					num157 = num158;
					num159 = num160;
					num161 = num162;
					num163 = num164;
					obj87 = obj88;
					obj89 = obj90;
					obj91 = obj92;
					obj93 = obj94;
					num165 = num166;
					num167 = num168;
					num169 = storyFlowAnimationSubmission.rootTime;
					goto IL_06f8;
				case 32:
				{
					int num149 = num150;
					int num151 = num152;
					int num153 = num154;
					int num155 = num156;
					if (!hasValue)
					{
						num18 = num155;
						num16 = num153;
						num14 = num151;
						num12 = num149;
						num = 2;
					}
					else
					{
						num18 = num155;
						num16 = num153;
						num14 = num151;
						num12 = num149;
						num = 17;
					}
					break;
				}
				case 14:
				{
					int num129 = num130;
					int num131 = num132;
					int num133 = num134;
					int num135 = num136;
					object obj72 = obj73;
					object obj74 = obj75;
					object obj76 = obj77;
					if (!hasValue)
					{
						obj78 = obj76;
						obj79 = obj74;
						obj80 = obj72;
						num137 = num135;
						num138 = num133;
						num139 = num131;
						num140 = num129;
						num = 1;
					}
					else
					{
						obj78 = obj76;
						obj79 = obj74;
						obj80 = obj72;
						num137 = num135;
						num138 = num133;
						num139 = num131;
						num140 = num129;
						num = 0;
					}
					break;
				}
				case 25:
				{
					int num106 = num61;
					int num107 = num59;
					int num108 = num57;
					int num109 = num55;
					object obj52 = obj27;
					object obj53 = obj25;
					object obj54 = obj23;
					object obj55 = obj21;
					int num110 = num53;
					if (!hasValue)
					{
						num104 = num110;
						obj51 = obj55;
						obj49 = obj54;
						obj47 = obj53;
						obj45 = obj52;
						num102 = num109;
						num100 = num108;
						num98 = num107;
						num96 = num106;
						num = 33;
					}
					else
					{
						num104 = num110;
						obj51 = obj55;
						obj49 = obj54;
						obj47 = obj53;
						obj45 = obj52;
						num102 = num109;
						num100 = num108;
						num98 = num107;
						num96 = num106;
						num = 19;
					}
					break;
				}
				case 34:
				{
					int num71 = num72;
					int num73 = num74;
					int num75 = num76;
					int num77 = num78;
					object obj32 = obj33;
					object obj34 = obj35;
					object obj36 = obj37;
					object obj38 = obj39;
					int num79 = num80;
					int num81 = num82;
					float num83 = num84;
					int num85 = num86;
					if (frame.clipBindings == null)
					{
						num87 = num85;
						num88 = num83;
						num89 = num81;
						num90 = num79;
						obj40 = obj38;
						obj41 = obj36;
						obj42 = obj34;
						obj43 = obj32;
						num91 = num77;
						num92 = num75;
						num93 = num73;
						num94 = num71;
						num = 35;
					}
					else
					{
						num87 = num85;
						num88 = num83;
						num89 = num81;
						num90 = num79;
						obj40 = obj38;
						obj41 = obj36;
						obj42 = obj34;
						obj43 = obj32;
						num91 = num77;
						num92 = num75;
						num93 = num73;
						num94 = num71;
						num = 23;
					}
					break;
				}
				case 2:
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					text = "<none>";
					goto IL_0512;
				case 18:
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = num34;
					obj11 = obj12;
					text2 = StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerTypeName((obj5));
					goto IL_0554;
				case 9:
				{
					storyFlowAnimationSubmission = storyFlowAnimationSubmission2;
					StoryFlowAnimationLayerType storyFlowAnimationLayerType = frame.layerType;
					bool flag = frame.hasSubmission;
					bool flag2 = ((StoryFlowResolvedAnimationLayerFrame*)((nint)(&frame)))->hasPose;
					if (!hasValue)
					{
						num50 = (flag2 ? 1 : 0);
						num51 = (flag ? 1 : 0);
						num52 = (int)storyFlowAnimationLayerType;
						num = 27;
					}
					else
					{
						num50 = (flag2 ? 1 : 0);
						num51 = (flag ? 1 : 0);
						num52 = (int)storyFlowAnimationLayerType;
						num = 28;
					}
					break;
				}
				case 10:
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					obj13 = obj14;
					obj15 = obj16;
					obj17 = obj18;
					obj19 = obj20;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_075e;
				case 20:
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = num34;
					obj11 = obj12;
					text2 = "<none>";
					goto IL_0554;
				case 8:
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					obj6 = obj7;
					obj8 = obj9;
					obj10 = null;
					goto IL_059c;
				case 17:
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					text = StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerName((obj5));
					goto IL_0512;
				case 21:
					{
						return new StoryFlowRuntimeResolvedLayerDebugSnapshot((StoryFlowAnimationLayerType)num2, (byte)num3 != 0, (byte)num4 != 0, (StoryFlowTrackStateKind)num5, (string)obj, (string)obj2, (UnityEngine.Object)obj3, (string)obj4, num6, num7, num8, num9, num10, frame.usesRealtimeSampling, frame.transitionMode, frame.layerSettings.faceBlendShapeMaskProfile);
					}
					IL_063e:
					num53 = num54;
					obj21 = obj22;
					obj23 = obj24;
					obj25 = obj26;
					obj27 = obj28;
					num55 = num56;
					num57 = num58;
					num59 = num60;
					num61 = num62;
					num = 25;
					break;
					IL_0554:
					obj29 = text2;
					obj30 = obj11;
					num63 = num33;
					num64 = num31;
					num65 = num29;
					num66 = num27;
					num = 15;
					break;
					IL_0512:
					obj31 = text;
					num67 = num17;
					num68 = num15;
					num69 = num13;
					num70 = num11;
					num = 16;
					break;
					IL_075e:
					num86 = num49;
					num84 = num47;
					num82 = num45;
					num80 = num43;
					obj39 = obj19;
					obj37 = obj17;
					obj35 = obj15;
					obj33 = obj13;
					num78 = num41;
					num76 = num39;
					num74 = num37;
					num72 = num35;
					num = 34;
					break;
					IL_0698:
					num111 = num105;
					num112 = num103;
					obj56 = obj50;
					obj57 = obj48;
					obj58 = obj46;
					obj59 = obj44;
					num113 = num101;
					num114 = num99;
					num115 = num97;
					num116 = num95;
					num = 31;
					break;
					IL_059c:
					obj77 = obj10;
					obj75 = obj8;
					obj73 = obj6;
					num136 = num25;
					num134 = num23;
					num132 = num21;
					num130 = num19;
					num = 14;
					break;
					IL_07ca:
					num10 = num192;
					num9 = num191;
					num8 = num190;
					num7 = num189;
					num6 = num188;
					obj4 = obj107;
					obj3 = obj106;
					obj2 = obj105;
					obj = obj104;
					num5 = num187;
					num4 = num186;
					num3 = num185;
					num2 = num184;
					num = 21;
					break;
					IL_0496:
					obj108 = obj95;
					num = 12;
					break;
					IL_04a4:
					storyFlowAnimationSubmission2 = storyFlowAnimationSubmission3;
					num = 9;
					break;
					IL_06f8:
					num183 = num169;
					num181 = num167;
					num179 = num165;
					obj103 = obj93;
					obj101 = obj91;
					obj99 = obj89;
					obj97 = obj87;
					num177 = num163;
					num175 = num161;
					num173 = num159;
					num171 = num157;
					num = 30;
					break;
					IL_04d6:
					num156 = num196;
					num154 = num195;
					num152 = num194;
					num150 = num193;
					num = 32;
					break;
					IL_05ea:
					obj67 = obj86;
					obj65 = obj85;
					obj63 = obj84;
					obj61 = obj83;
					num124 = num148;
					num122 = num147;
					num120 = num146;
					num118 = num145;
					num = 3;
					break;
				}
			}
		}

		private StoryFlowRuntimeResolvedLayerDebugSnapshot(StoryFlowAnimationLayerType layerType, bool hasSubmission, bool hasPose, StoryFlowTrackStateKind stateKind, string ownerName, string ownerType, UnityEngine.Object ownerObject, string trackId, int priority, int submitOrder, float rootTime, int poseCount, int clipBindingCount, bool usesRealtimeSampling, StoryFlowTransitionMode transitionMode, StoryFlowFaceBlendShapeMaskProfile faceBlendShapeMaskProfile)
		{
			int num = 7;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference6 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference11 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference3 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference7 = default;
			object obj5 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference9 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference12 = default;
			object obj8 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference4 = default;
			object obj3 = default;
			ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference = default;
			object obj = default;
			while (true)
			{
				ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference5;
				object obj4;
				ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference10;
				object obj7;
				ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference2;
				object obj2;
				ref StoryFlowRuntimeResolvedLayerDebugSnapshot reference8;
				object obj6;
				switch (num)
				{
				case 11:
					reference5 = ref reference6;
					obj4 = null;
					goto IL_01a2;
				case 0:
					reference10 = ref reference11;
					obj7 = faceBlendShapeMaskProfile.faceMouthMaskClip;
					goto IL_01f2;
				case 8:
					reference2 = ref reference3;
					obj2 = faceBlendShapeMaskProfile.faceBoneClearClip;
					goto IL_021b;
				case 5:
					reference7.fullFaceClearClip = (AnimationClip)obj5;
					if (!(UnityEngine.Object)(faceBlendShapeMaskProfile) != (UnityEngine.Object)(null))
					{
						reference9 = ref this;
						num = 4;
					}
					else
					{
						reference9 = ref this;
						num = 3;
					}
					continue;
				case 3:
					reference8 = ref reference9;
					obj6 = faceBlendShapeMaskProfile.faceUpperMaskClip;
					goto IL_01c9;
				case 1:
					reference12.faceUpperMaskClip = (AnimationClip)obj8;
					if (!(UnityEngine.Object)(faceBlendShapeMaskProfile) != (UnityEngine.Object)(null))
					{
						reference11 = ref this;
						num = 9;
					}
					else
					{
						reference11 = ref this;
						num = 0;
					}
					continue;
				case 12:
					reference5 = ref reference6;
					obj4 = faceBlendShapeMaskProfile.fullFaceClearClip;
					goto IL_01a2;
				case 9:
					reference10 = ref reference11;
					obj7 = null;
					goto IL_01f2;
				case 4:
					reference8 = ref reference9;
					obj6 = null;
					goto IL_01c9;
				case 2:
					reference4.faceMouthMaskClip = (AnimationClip)obj3;
					if (!(UnityEngine.Object)(faceBlendShapeMaskProfile) != (UnityEngine.Object)(null))
					{
						reference3 = ref this;
						num = 10;
					}
					else
					{
						reference3 = ref this;
						num = 8;
					}
					continue;
				case 10:
					reference2 = ref reference3;
					obj2 = null;
					goto IL_021b;
				case 6:
					{
						reference.faceBoneClearClip = (AnimationClip)obj;
						return;
					}
					IL_01a2:
					obj5 = obj4;
					reference7 = ref reference5;
					num = 5;
					continue;
					IL_021b:
					obj = obj2;
					reference = ref reference2;
					num = 6;
					continue;
					IL_01f2:
					obj3 = obj7;
					reference4 = ref reference10;
					num = 2;
					continue;
					IL_01c9:
					obj8 = obj6;
					reference12 = ref reference8;
					num = 1;
					continue;
				}
				this.layerType = layerType;
				this.hasSubmission = hasSubmission;
				this.hasPose = hasPose;
				this.stateKind = stateKind;
				this.ownerName = ownerName;
				this.ownerType = ownerType;
				this.ownerObject = ownerObject;
				this.trackId = trackId;
				this.priority = priority;
				this.submitOrder = submitOrder;
				this.rootTime = rootTime;
				this.poseCount = poseCount;
				this.clipBindingCount = clipBindingCount;
				this.usesRealtimeSampling = usesRealtimeSampling;
				this.transitionMode = transitionMode;
				this.faceBlendShapeMaskProfile = faceBlendShapeMaskProfile;
				if (!(UnityEngine.Object)(faceBlendShapeMaskProfile) != (UnityEngine.Object)(null))
				{
					reference6 = ref this;
					num = 11;
				}
				else
				{
					reference6 = ref this;
					num = 12;
				}
			}
		}
	}
}
