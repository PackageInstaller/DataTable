namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementMotionWarpBranchDebugSnapshot(bool isValid, int slotId, string presetName, int placementSourceId, int branchIndex, float rootTime, float localTime, float branchStartTime, float weight, float blendDuration, Vector3 anchorPosition, Quaternion anchorRotation, bool hasRootMotionDelta, Vector3 rootMotionDeltaPosition, Quaternion rootMotionDeltaRotation, bool hasFinalState, Vector3 finalPosition, Quaternion finalRotation, string sourceName)
	{
		public readonly bool isValid = isValid;

		public readonly int slotId = slotId;

		public readonly string presetName = presetName;

		public readonly int placementSourceId = placementSourceId;

		public readonly int branchIndex = branchIndex;

		public readonly float rootTime = rootTime;

		public readonly float localTime = localTime;

		public readonly float branchStartTime = branchStartTime;

		public readonly float weight = weight;

		public readonly float blendDuration = blendDuration;

		public readonly Vector3 anchorPosition = anchorPosition;

		public readonly Quaternion anchorRotation = anchorRotation;

		public readonly bool hasRootMotionDelta = hasRootMotionDelta;

		public readonly Vector3 rootMotionDeltaPosition = rootMotionDeltaPosition;

		public readonly Quaternion rootMotionDeltaRotation = rootMotionDeltaRotation;

		public readonly bool hasFinalState = hasFinalState;

		public readonly Vector3 finalPosition = finalPosition;

		public readonly Quaternion finalRotation = finalRotation;

		public readonly string sourceName = sourceName;

		internal unsafe static StoryFlowPlacementMotionWarpBranchDebugSnapshot FromBranch(StoryFlowPlacementMotionBranch branch)
		{
			int num = 7;
			int num155 = default;
			int num157 = default;
			StoryFlowPlacementBranchKey branchKey = default;
			int num168 = default;
			int num167 = default;
			object obj18 = default;
			int num166 = default;
			int num165 = default;
			float num164 = default;
			float num163 = default;
			float num162 = default;
			float num161 = default;
			float num160 = default;
			Vector3 vector30 = default;
			Quaternion quaternion25 = default;
			int num159 = default;
			Vector3 vector29 = default;
			Quaternion quaternion24 = default;
			int num158 = default;
			Vector3 vector28 = default;
			Quaternion quaternion23 = default;
			StoryFlowPlacementBranchAnchor placementAnchor = default;
			Quaternion quaternion14 = default;
			Vector3 vector16 = default;
			int num74 = default;
			Quaternion quaternion12 = default;
			Vector3 vector14 = default;
			int num72 = default;
			Quaternion quaternion10 = default;
			Vector3 vector12 = default;
			float num70 = default;
			float num68 = default;
			float num66 = default;
			float num64 = default;
			float num62 = default;
			int num60 = default;
			int num58 = default;
			object obj8 = default;
			int num56 = default;
			int num54 = default;
			int num96 = default;
			int num98 = default;
			object obj12 = default;
			int num100 = default;
			int num102 = default;
			float num104 = default;
			float num106 = default;
			float num108 = default;
			float num110 = default;
			float num112 = default;
			Vector3 vector21 = default;
			Quaternion quaternion18 = default;
			int num114 = default;
			Vector3 vector23 = default;
			StoryFlowRootMotionDelta rootMotionDelta = default;
			int num205 = default;
			int num204 = default;
			object obj22 = default;
			int num203 = default;
			int num202 = default;
			float num201 = default;
			float num200 = default;
			float num199 = default;
			float num198 = default;
			float num197 = default;
			Vector3 vector35 = default;
			Quaternion quaternion27 = default;
			int num196 = default;
			Vector3 vector34 = default;
			Quaternion quaternion26 = default;
			StoryFlowTransformState finalState = default;
			int num238 = default;
			Quaternion quaternion34 = default;
			Vector3 vector42 = default;
			int num236 = default;
			Quaternion quaternion32 = default;
			Vector3 vector40 = default;
			float num234 = default;
			float num232 = default;
			float num230 = default;
			float num228 = default;
			float num226 = default;
			int num224 = default;
			int num222 = default;
			object obj25 = default;
			int num220 = default;
			int num218 = default;
			int num195 = default;
			int num194 = default;
			object obj21 = default;
			int num193 = default;
			int num192 = default;
			float num191 = default;
			float num190 = default;
			float num189 = default;
			float num188 = default;
			float num187 = default;
			Vector3 vector33 = default;
			int num144 = default;
			int num146 = default;
			object obj17 = default;
			StoryFlowTransformState anchorState = default;
			float num52 = default;
			float num50 = default;
			float num48 = default;
			float num46 = default;
			float num44 = default;
			int num42 = default;
			int num40 = default;
			object obj6 = default;
			int num38 = default;
			int num36 = default;
			int num124 = default;
			int num123 = default;
			object obj13 = default;
			int num122 = default;
			int num121 = default;
			float num120 = default;
			float num119 = default;
			float num118 = default;
			float num117 = default;
			float num116 = default;
			Vector3 vector25 = default;
			Quaternion quaternion20 = default;
			int num115 = default;
			Vector3 vector24 = default;
			int num240 = default;
			int num242 = default;
			object obj27 = default;
			int num244 = default;
			int num246 = default;
			float num248 = default;
			float num250 = default;
			float num252 = default;
			float num254 = default;
			float num256 = default;
			Vector3 vector45 = default;
			Quaternion quaternion36 = default;
			int num258 = default;
			Vector3 vector47 = default;
			Quaternion quaternion38 = default;
			int num260 = default;
			Vector3 vector49 = default;
			Vector3 vector9 = default;
			int num34 = default;
			Quaternion quaternion7 = default;
			Vector3 vector7 = default;
			int num32 = default;
			Quaternion quaternion5 = default;
			Vector3 vector5 = default;
			float num30 = default;
			float num28 = default;
			float num26 = default;
			float num24 = default;
			float num22 = default;
			int num20 = default;
			int num18 = default;
			object obj4 = default;
			int num16 = default;
			int num14 = default;
			int num170 = default;
			int num172 = default;
			object obj20 = default;
			int num174 = default;
			int num176 = default;
			float num178 = default;
			float num180 = default;
			float num182 = default;
			float num184 = default;
			float num186 = default;
			Vector3 vector32 = default;
			int num126 = default;
			int num128 = default;
			object obj15 = default;
			int num130 = default;
			int num132 = default;
			float num134 = default;
			float num136 = default;
			float num138 = default;
			float num140 = default;
			float num142 = default;
			Vector3 vector27 = default;
			Quaternion quaternion22 = default;
			int num94 = default;
			Quaternion quaternion16 = default;
			Vector3 vector18 = default;
			float num92 = default;
			float num90 = default;
			float num88 = default;
			float num86 = default;
			float num84 = default;
			int num82 = default;
			int num80 = default;
			object obj10 = default;
			int num78 = default;
			int num76 = default;
			int num2 = default;
			int num3 = default;
			object obj = default;
			int num4 = default;
			int num5 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			float num10 = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
			int num11 = default;
			Vector3 vector2 = default;
			Quaternion quaternion2 = default;
			int num12 = default;
			Vector3 vector3 = default;
			Quaternion quaternion3 = default;
			object obj2 = default;
			while (true)
			{
				int num154;
				int num156;
				string text2;
				int num95;
				int num97;
				object obj11;
				int num99;
				int num101;
				float num103;
				float num105;
				float num107;
				float num109;
				float num111;
				Vector3 vector20;
				Quaternion quaternion17;
				int num113;
				Vector3 vector22;
				Quaternion quaternion19;
				int num261;
				int num262;
				object obj28;
				int num263;
				int num264;
				float num265;
				float num266;
				float num267;
				float num268;
				float num269;
				Vector3 vector50;
				Quaternion quaternion39;
				int num217;
				int num219;
				object obj24;
				int num221;
				int num223;
				float num225;
				float num227;
				float num229;
				float num231;
				float num233;
				Vector3 vector39;
				Quaternion quaternion31;
				int num235;
				Vector3 vector41;
				Quaternion quaternion33;
				int num237;
				Vector3 vector43;
				int num35;
				int num37;
				object obj5;
				int num39;
				int num41;
				float num43;
				float num45;
				float num47;
				float num49;
				float num51;
				Vector3 vector10;
				int num13;
				int num15;
				object obj3;
				int num17;
				int num19;
				float num21;
				float num23;
				float num25;
				float num27;
				float num29;
				Vector3 vector4;
				Quaternion quaternion4;
				int num31;
				Vector3 vector6;
				Quaternion quaternion6;
				int num33;
				Vector3 vector8;
				Quaternion quaternion8;
				int num53;
				int num55;
				object obj7;
				int num57;
				int num59;
				float num61;
				float num63;
				float num65;
				float num67;
				float num69;
				Vector3 vector11;
				Quaternion quaternion9;
				int num71;
				Vector3 vector13;
				Quaternion quaternion11;
				int num73;
				Vector3 vector15;
				Quaternion quaternion13;
				string text;
				int num75;
				int num77;
				object obj9;
				int num79;
				int num81;
				float num83;
				float num85;
				float num87;
				float num89;
				float num91;
				Vector3 vector17;
				Quaternion quaternion15;
				int num93;
				Vector3 vector19;
				switch (num)
				{
				case 1:
					num154 = num155;
					num156 = num157;
					text2 = ((UnityEngine.Object)(branchKey.placementPreset)).name;
					goto IL_04dc;
				case 20:
				{
					int num206 = num168;
					int num207 = num167;
					object obj23 = obj18;
					int num208 = num166;
					int num209 = num165;
					float num210 = num164;
					float num211 = num163;
					float num212 = num162;
					float num213 = num161;
					float num214 = num160;
					Vector3 vector36 = vector30;
					Quaternion quaternion28 = quaternion25;
					int num215 = num159;
					Vector3 vector37 = vector29;
					Quaternion quaternion29 = quaternion24;
					int num216 = num158;
					Vector3 vector38 = vector28;
					Quaternion quaternion30 = quaternion23;
					if (!string.IsNullOrEmpty(placementAnchor.sourceInfo.displayName))
					{
						quaternion14 = quaternion30;
						vector16 = vector38;
						num74 = num216;
						quaternion12 = quaternion29;
						vector14 = vector37;
						num72 = num215;
						quaternion10 = quaternion28;
						vector12 = vector36;
						num70 = num214;
						num68 = num213;
						num66 = num212;
						num64 = num211;
						num62 = num210;
						num60 = num209;
						num58 = num208;
						obj8 = obj23;
						num56 = num207;
						num54 = num206;
						num = 2;
					}
					else
					{
						quaternion14 = quaternion30;
						vector16 = vector38;
						num74 = num216;
						quaternion12 = quaternion29;
						vector14 = vector37;
						num72 = num215;
						quaternion10 = quaternion28;
						vector12 = vector36;
						num70 = num214;
						num68 = num213;
						num66 = num212;
						num64 = num211;
						num62 = num210;
						num60 = num209;
						num58 = num208;
						obj8 = obj23;
						num56 = num207;
						num54 = num206;
						num = 6;
					}
					break;
				}
				case 13:
					num95 = num96;
					num97 = num98;
					obj11 = obj12;
					num99 = num100;
					num101 = num102;
					num103 = num104;
					num105 = num106;
					num107 = num108;
					num109 = num110;
					num111 = num112;
					vector20 = vector21;
					quaternion17 = quaternion18;
					num113 = num114;
					vector22 = vector23;
					quaternion19 = rootMotionDelta.deltaRotation;
					goto IL_067c;
				case 10:
				{
					int num280 = num205;
					int num281 = num204;
					object obj30 = obj22;
					int num282 = num203;
					int num283 = num202;
					float num284 = num201;
					float num285 = num200;
					float num286 = num199;
					float num287 = num198;
					float num288 = num197;
					Vector3 vector53 = vector35;
					Quaternion quaternion41 = quaternion27;
					int num289 = num196;
					Vector3 vector54 = vector34;
					Quaternion quaternion42 = quaternion26;
					bool flag2 = finalState.isValid;
					if (!finalState.hasPosition)
					{
						num238 = (flag2 ? 1 : 0);
						quaternion34 = quaternion42;
						vector42 = vector54;
						num236 = num289;
						quaternion32 = quaternion41;
						vector40 = vector53;
						num234 = num288;
						num232 = num287;
						num230 = num286;
						num228 = num285;
						num226 = num284;
						num224 = num283;
						num222 = num282;
						obj25 = obj30;
						num220 = num281;
						num218 = num280;
						num = 4;
					}
					else
					{
						num238 = (flag2 ? 1 : 0);
						quaternion34 = quaternion42;
						vector42 = vector54;
						num236 = num289;
						quaternion32 = quaternion41;
						vector40 = vector53;
						num234 = num288;
						num232 = num287;
						num230 = num286;
						num228 = num285;
						num226 = num284;
						num224 = num283;
						num222 = num282;
						obj25 = obj30;
						num220 = num281;
						num218 = num280;
						num = 9;
					}
					break;
				}
				case 8:
					num261 = num195;
					num262 = num194;
					obj28 = obj21;
					num263 = num193;
					num264 = num192;
					num265 = num191;
					num266 = num190;
					num267 = num189;
					num268 = num188;
					num269 = num187;
					vector50 = vector33;
					quaternion39 = Quaternion.identity;
					goto IL_0594;
				case 18:
				{
					int num143 = num144;
					int num145 = num146;
					object obj16 = obj17;
					int num147 = branchKey.placementSourceId;
					int num148 = branchKey.branchIndex;
					float num149 = placementAnchor.rootTime;
					float num150 = placementAnchor.localTime;
					float num151 = Mathf.Max((1913848805), (placementAnchor.rootTime - placementAnchor.localTime));
					float num152 = branch.weight;
					float num153 = placementAnchor.blendDuration;
					if (!anchorState.hasPosition)
					{
						num52 = num153;
						num50 = num152;
						num48 = num151;
						num46 = num150;
						num44 = num149;
						num42 = num148;
						num40 = num147;
						obj6 = obj16;
						num38 = num145;
						num36 = num143;
						num = 15;
					}
					else
					{
						num52 = num153;
						num50 = num152;
						num48 = num151;
						num46 = num150;
						num44 = num149;
						num42 = num148;
						num40 = num147;
						obj6 = obj16;
						num38 = num145;
						num36 = num143;
						num = 0;
					}
					break;
				}
				default:
				{
					placementAnchor = branch.placementAnchor;
					branchKey = placementAnchor.branchKey;
					anchorState = placementAnchor.anchorState;
					rootMotionDelta = branch.rootMotionDelta;
					finalState = branch.finalState;
					bool flag3 = branch.isValid;
					int num290 = ((StoryFlowPlacementBranchAnchor*)((nint)(&placementAnchor)))->slotId;
					if (!(UnityEngine.Object)(branchKey.placementPreset) != (UnityEngine.Object)(null))
					{
						num157 = num290;
						num155 = (flag3 ? 1 : 0);
						num = 17;
					}
					else
					{
						num157 = num290;
						num155 = (flag3 ? 1 : 0);
						num = 1;
					}
					break;
				}
				case 19:
				{
					int num270 = num124;
					int num271 = num123;
					object obj29 = obj13;
					int num272 = num122;
					int num273 = num121;
					float num274 = num120;
					float num275 = num119;
					float num276 = num118;
					float num277 = num117;
					float num278 = num116;
					Vector3 vector51 = vector25;
					Quaternion quaternion40 = quaternion20;
					int num279 = num115;
					Vector3 vector52 = vector24;
					if (!rootMotionDelta.hasRotation)
					{
						vector23 = vector52;
						num114 = num279;
						quaternion18 = quaternion40;
						vector21 = vector51;
						num112 = num278;
						num110 = num277;
						num108 = num276;
						num106 = num275;
						num104 = num274;
						num102 = num273;
						num100 = num272;
						obj12 = obj29;
						num98 = num271;
						num96 = num270;
						num = 5;
					}
					else
					{
						vector23 = vector52;
						num114 = num279;
						quaternion18 = quaternion40;
						vector21 = vector51;
						num112 = num278;
						num110 = num277;
						num108 = num276;
						num106 = num275;
						num104 = num274;
						num102 = num273;
						num100 = num272;
						obj12 = obj29;
						num98 = num271;
						num96 = num270;
						num = 13;
					}
					break;
				}
				case 22:
					num261 = num195;
					num262 = num194;
					obj28 = obj21;
					num263 = num193;
					num264 = num192;
					num265 = num191;
					num266 = num190;
					num267 = num189;
					num268 = num188;
					num269 = num187;
					vector50 = vector33;
					quaternion39 = anchorState.rotation;
					goto IL_0594;
				case 4:
					num217 = num218;
					num219 = num220;
					obj24 = obj25;
					num221 = num222;
					num223 = num224;
					num225 = num226;
					num227 = num228;
					num229 = num230;
					num231 = num232;
					num233 = num234;
					vector39 = vector40;
					quaternion31 = quaternion32;
					num235 = num236;
					vector41 = vector42;
					quaternion33 = quaternion34;
					num237 = num238;
					vector43 = default;
					goto IL_06fe;
				case 21:
				{
					int num239 = num240;
					int num241 = num242;
					object obj26 = obj27;
					int num243 = num244;
					int num245 = num246;
					float num247 = num248;
					float num249 = num250;
					float num251 = num252;
					float num253 = num254;
					float num255 = num256;
					Vector3 vector44 = vector45;
					Quaternion quaternion35 = quaternion36;
					int num257 = num258;
					Vector3 vector46 = vector47;
					Quaternion quaternion37 = quaternion38;
					int num259 = num260;
					Vector3 vector48 = vector49;
					if (!finalState.hasRotation)
					{
						vector9 = vector48;
						num34 = num259;
						quaternion7 = quaternion37;
						vector7 = vector46;
						num32 = num257;
						quaternion5 = quaternion35;
						vector5 = vector44;
						num30 = num255;
						num28 = num253;
						num26 = num251;
						num24 = num249;
						num22 = num247;
						num20 = num245;
						num18 = num243;
						obj4 = obj26;
						num16 = num241;
						num14 = num239;
						num = 11;
					}
					else
					{
						vector9 = vector48;
						num34 = num259;
						quaternion7 = quaternion37;
						vector7 = vector46;
						num32 = num257;
						quaternion5 = quaternion35;
						vector5 = vector44;
						num30 = num255;
						num28 = num253;
						num26 = num251;
						num24 = num249;
						num22 = num247;
						num20 = num245;
						num18 = num243;
						obj4 = obj26;
						num16 = num241;
						num14 = num239;
						num = 12;
					}
					break;
				}
				case 0:
					num35 = num36;
					num37 = num38;
					obj5 = obj6;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = num52;
					vector10 = anchorState.position;
					goto IL_052e;
				case 9:
					num217 = num218;
					num219 = num220;
					obj24 = obj25;
					num221 = num222;
					num223 = num224;
					num225 = num226;
					num227 = num228;
					num229 = num230;
					num231 = num232;
					num233 = num234;
					vector39 = vector40;
					quaternion31 = quaternion32;
					num235 = num236;
					vector41 = vector42;
					quaternion33 = quaternion34;
					num237 = num238;
					vector43 = finalState.position;
					goto IL_06fe;
				case 24:
				{
					int num169 = num170;
					int num171 = num172;
					object obj19 = obj20;
					int num173 = num174;
					int num175 = num176;
					float num177 = num178;
					float num179 = num180;
					float num181 = num182;
					float num183 = num184;
					float num185 = num186;
					Vector3 vector31 = vector32;
					if (!anchorState.hasRotation)
					{
						vector33 = vector31;
						num187 = num185;
						num188 = num183;
						num189 = num181;
						num190 = num179;
						num191 = num177;
						num192 = num175;
						num193 = num173;
						obj21 = obj19;
						num194 = num171;
						num195 = num169;
						num = 8;
					}
					else
					{
						vector33 = vector31;
						num187 = num185;
						num188 = num183;
						num189 = num181;
						num190 = num179;
						num191 = num177;
						num192 = num175;
						num193 = num173;
						obj21 = obj19;
						num194 = num171;
						num195 = num169;
						num = 22;
					}
					break;
				}
				case 12:
					num13 = num14;
					num15 = num16;
					obj3 = obj4;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					vector4 = vector5;
					quaternion4 = quaternion5;
					num31 = num32;
					vector6 = vector7;
					quaternion6 = quaternion7;
					num33 = num34;
					vector8 = vector9;
					quaternion8 = finalState.rotation;
					goto IL_0788;
				case 17:
					num154 = num155;
					num156 = num157;
					text2 = "<默认世界原点>";
					goto IL_04dc;
				case 23:
				{
					int num125 = num126;
					int num127 = num128;
					object obj14 = obj15;
					int num129 = num130;
					int num131 = num132;
					float num133 = num134;
					float num135 = num136;
					float num137 = num138;
					float num139 = num140;
					float num141 = num142;
					Vector3 vector26 = vector27;
					Quaternion quaternion21 = quaternion22;
					bool flag = rootMotionDelta.isValid;
					if (!rootMotionDelta.hasPosition)
					{
						num94 = (flag ? 1 : 0);
						quaternion16 = quaternion21;
						vector18 = vector26;
						num92 = num141;
						num90 = num139;
						num88 = num137;
						num86 = num135;
						num84 = num133;
						num82 = num131;
						num80 = num129;
						obj10 = obj14;
						num78 = num127;
						num76 = num125;
						num = 14;
					}
					else
					{
						num94 = (flag ? 1 : 0);
						quaternion16 = quaternion21;
						vector18 = vector26;
						num92 = num141;
						num90 = num139;
						num88 = num137;
						num86 = num135;
						num84 = num133;
						num82 = num131;
						num80 = num129;
						obj10 = obj14;
						num78 = num127;
						num76 = num125;
						num = 16;
					}
					break;
				}
				case 6:
					num53 = num54;
					num55 = num56;
					obj7 = obj8;
					num57 = num58;
					num59 = num60;
					num61 = num62;
					num63 = num64;
					num65 = num66;
					num67 = num68;
					num69 = num70;
					vector11 = vector12;
					quaternion9 = quaternion10;
					num71 = num72;
					vector13 = vector14;
					quaternion11 = quaternion12;
					num73 = num74;
					vector15 = vector16;
					quaternion13 = quaternion14;
					text = "<无>";
					goto IL_0818;
				case 16:
					num75 = num76;
					num77 = num78;
					obj9 = obj10;
					num79 = num80;
					num81 = num82;
					num83 = num84;
					num85 = num86;
					num87 = num88;
					num89 = num90;
					num91 = num92;
					vector17 = vector18;
					quaternion15 = quaternion16;
					num93 = num94;
					vector19 = rootMotionDelta.deltaPosition;
					goto IL_0604;
				case 5:
					num95 = num96;
					num97 = num98;
					obj11 = obj12;
					num99 = num100;
					num101 = num102;
					num103 = num104;
					num105 = num106;
					num107 = num108;
					num109 = num110;
					num111 = num112;
					vector20 = vector21;
					quaternion17 = quaternion18;
					num113 = num114;
					vector22 = vector23;
					quaternion19 = Quaternion.identity;
					goto IL_067c;
				case 14:
					num75 = num76;
					num77 = num78;
					obj9 = obj10;
					num79 = num80;
					num81 = num82;
					num83 = num84;
					num85 = num86;
					num87 = num88;
					num89 = num90;
					num91 = num92;
					vector17 = vector18;
					quaternion15 = quaternion16;
					num93 = num94;
					vector19 = default;
					goto IL_0604;
				case 2:
					num53 = num54;
					num55 = num56;
					obj7 = obj8;
					num57 = num58;
					num59 = num60;
					num61 = num62;
					num63 = num64;
					num65 = num66;
					num67 = num68;
					num69 = num70;
					vector11 = vector12;
					quaternion9 = quaternion10;
					num71 = num72;
					vector13 = vector14;
					quaternion11 = quaternion12;
					num73 = num74;
					vector15 = vector16;
					quaternion13 = quaternion14;
					text = placementAnchor.sourceInfo.displayName;
					goto IL_0818;
				case 15:
					num35 = num36;
					num37 = num38;
					obj5 = obj6;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = num52;
					vector10 = default;
					goto IL_052e;
				case 11:
					num13 = num14;
					num15 = num16;
					obj3 = obj4;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					vector4 = vector5;
					quaternion4 = quaternion5;
					num31 = num32;
					vector6 = vector7;
					quaternion6 = quaternion7;
					num33 = num34;
					vector8 = vector9;
					quaternion8 = Quaternion.identity;
					goto IL_0788;
				case 3:
					{
						return new StoryFlowPlacementMotionWarpBranchDebugSnapshot((byte)num2 != 0, num3, (string)obj, num4, num5, num6, num7, num8, num9, num10, vector, quaternion, (byte)num11 != 0, vector2, quaternion2, (byte)num12 != 0, vector3, quaternion3, (string)obj2);
					}
					IL_0604:
					vector24 = vector19;
					num115 = num93;
					quaternion20 = quaternion15;
					vector25 = vector17;
					num116 = num91;
					num117 = num89;
					num118 = num87;
					num119 = num85;
					num120 = num83;
					num121 = num81;
					num122 = num79;
					obj13 = obj9;
					num123 = num77;
					num124 = num75;
					num = 19;
					break;
					IL_0818:
					obj2 = text;
					quaternion3 = quaternion13;
					vector3 = vector15;
					num12 = num73;
					quaternion2 = quaternion11;
					vector2 = vector13;
					num11 = num71;
					quaternion = quaternion9;
					vector = vector11;
					num10 = num69;
					num9 = num67;
					num8 = num65;
					num7 = num63;
					num6 = num61;
					num5 = num59;
					num4 = num57;
					obj = obj7;
					num3 = num55;
					num2 = num53;
					num = 3;
					break;
					IL_0788:
					quaternion23 = quaternion8;
					vector28 = vector8;
					num158 = num33;
					quaternion24 = quaternion6;
					vector29 = vector6;
					num159 = num31;
					quaternion25 = quaternion4;
					vector30 = vector4;
					num160 = num29;
					num161 = num27;
					num162 = num25;
					num163 = num23;
					num164 = num21;
					num165 = num19;
					num166 = num17;
					obj18 = obj3;
					num167 = num15;
					num168 = num13;
					num = 20;
					break;
					IL_067c:
					quaternion26 = quaternion19;
					vector34 = vector22;
					num196 = num113;
					quaternion27 = quaternion17;
					vector35 = vector20;
					num197 = num111;
					num198 = num109;
					num199 = num107;
					num200 = num105;
					num201 = num103;
					num202 = num101;
					num203 = num99;
					obj22 = obj11;
					num204 = num97;
					num205 = num95;
					num = 10;
					break;
					IL_052e:
					vector32 = vector10;
					num186 = num51;
					num184 = num49;
					num182 = num47;
					num180 = num45;
					num178 = num43;
					num176 = num41;
					num174 = num39;
					obj20 = obj5;
					num172 = num37;
					num170 = num35;
					num = 24;
					break;
					IL_0594:
					quaternion22 = quaternion39;
					vector27 = vector50;
					num142 = num269;
					num140 = num268;
					num138 = num267;
					num136 = num266;
					num134 = num265;
					num132 = num264;
					num130 = num263;
					obj15 = obj28;
					num128 = num262;
					num126 = num261;
					num = 23;
					break;
					IL_06fe:
					vector49 = vector43;
					num260 = num237;
					quaternion38 = quaternion33;
					vector47 = vector41;
					num258 = num235;
					quaternion36 = quaternion31;
					vector45 = vector39;
					num256 = num233;
					num254 = num231;
					num252 = num229;
					num250 = num227;
					num248 = num225;
					num246 = num223;
					num244 = num221;
					obj27 = obj24;
					num242 = num219;
					num240 = num217;
					num = 21;
					break;
					IL_04dc:
					obj17 = text2;
					num146 = num156;
					num144 = num154;
					num = 18;
					break;
				}
			}
		}
	}
}
