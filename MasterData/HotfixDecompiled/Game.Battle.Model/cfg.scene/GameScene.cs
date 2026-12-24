namespace cfg.scene
{
	[Serializable]
	[Name("游戏场景", 0)]
	public sealed class GameScene : CBasesScene
	{
		[fsSerializeAs("scene_type")]
		[LubanName("scene_type")]
		private cfg.common.ESceneType __scene_type;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("TeamDistance")]
		[LubanName("TeamDistance")]
		private FP __TeamDistance;

		[fsSerializeAs("SceneFeatures")]
		[LubanName("SceneFeatures")]
		private int[] __SceneFeatures;

		[fsSerializeAs("terrain")]
		[LubanName("terrain")]
		private int __terrain;

		[fsSerializeAs("PlayerTeamID")]
		[LubanName("PlayerTeamID")]
		private int __PlayerTeamID;

		[fsSerializeAs("ChallengeTeamID")]
		[LubanName("ChallengeTeamID")]
		private int __ChallengeTeamID;

		[fsSerializeAs("ChapterGenID")]
		[LubanName("ChapterGenID")]
		private int __ChapterGenID;

		[fsSerializeAs("RoundTotal")]
		[LubanName("RoundTotal")]
		private int __RoundTotal;

		[fsSerializeAs("PlayerLevel")]
		[LubanName("PlayerLevel")]
		private int __PlayerLevel;

		[fsSerializeAs("EnemyLevel")]
		[LubanName("EnemyLevel")]
		private int __EnemyLevel;

		[fsSerializeAs("story")]
		[LubanName("story")]
		private int[] __story;

		[fsSerializeAs("music_id")]
		[LubanName("music_id")]
		private int __music_id;

		[fsSerializeAs("Propertys")]
		[LubanName("Propertys")]
		private List<int> __Propertys;

		public const int __ID__ = 1949749432;

		public cfg.common.ESceneType SceneType
		{
			get
			{
				return __scene_type;
			}
			set
			{
				__scene_type = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public FP TeamDistance
		{
			get
			{
				return __TeamDistance;
			}
			set
			{
				__TeamDistance = value;
			}
		}

		public int[] SceneFeatures
		{
			get
			{
				return __SceneFeatures;
			}
			set
			{
				__SceneFeatures = value;
			}
		}

		public int Terrain
		{
			get
			{
				return __terrain;
			}
			set
			{
				__terrain = value;
			}
		}

		public int PlayerTeamID
		{
			get
			{
				return __PlayerTeamID;
			}
			set
			{
				__PlayerTeamID = value;
			}
		}

		public int ChallengeTeamID
		{
			get
			{
				return __ChallengeTeamID;
			}
			set
			{
				__ChallengeTeamID = value;
			}
		}

		public int ChapterGenID
		{
			get
			{
				return __ChapterGenID;
			}
			set
			{
				__ChapterGenID = value;
			}
		}

		public int RoundTotal
		{
			get
			{
				return __RoundTotal;
			}
			set
			{
				__RoundTotal = value;
			}
		}

		public int PlayerLevel
		{
			get
			{
				return __PlayerLevel;
			}
			set
			{
				__PlayerLevel = value;
			}
		}

		public int EnemyLevel
		{
			get
			{
				return __EnemyLevel;
			}
			set
			{
				__EnemyLevel = value;
			}
		}

		public int[] Story
		{
			get
			{
				return __story;
			}
			set
			{
				__story = value;
			}
		}

		public int MusicId
		{
			get
			{
				return __music_id;
			}
			set
			{
				__music_id = value;
			}
		}

		public List<int> Propertys
		{
			get
			{
				return __Propertys;
			}
			set
			{
				__Propertys = value;
			}
		}

		public GameScene(ByteBuf _buf)
		{
			int num = 7;
			int num6 = default;
			int num8 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					int num9 = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).Story[num6] = num9;
					num6 = ExprUtility.Add((num6), (1));
					goto IL_01e1;
				}
				default:
					base..ctor(_buf);
					((GameScene)(this)).SceneType = (cfg.common.ESceneType)(((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((GameScene)(this)).TeamDistance = (((ByteBuf)(_buf)).ReadFP64());
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).SceneFeatures = (new int[num8]);
					num5 = 0;
					goto IL_02eb;
				case 5:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).SceneFeatures[num5] = num4;
					num5 += 1;
					goto IL_02eb;
				}
				case 4:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).Propertys.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				case 3:
					((GameScene)(this)).MusicId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).Propertys = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 6:
					num = ((num5 >= num8) ? 2 : 5);
					continue;
				case 2:
					((GameScene)(this)).Terrain = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).PlayerTeamID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).ChallengeTeamID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).ChapterGenID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).RoundTotal = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).PlayerLevel = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).EnemyLevel = (((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).Story = (new int[num7]);
					num6 = 0;
					goto IL_01e1;
				case 0:
					num = ((num6 >= num7) ? 3 : 8);
					continue;
				case 1:
					{
						if (num2 < num3)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_02eb:
					num = 6;
					continue;
					IL_01e1:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 7;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num7 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).Propertys.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0083;
				}
				case 3:
					num = ((num4 >= num5) ? 6 : 5);
					break;
				case 4:
				{
					int num9 = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).Story[num7] = num9;
					num7 += 1;
					goto IL_009b;
				}
				case 0:
					num = ((num7 >= num6) ? 2 : 4);
					break;
				default:
					((GameScene)(this)).SceneType = (cfg.common.ESceneType)(((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((GameScene)(this)).TeamDistance = (((ByteBuf)(_buf)).ReadFP64());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).SceneFeatures = (new int[num5]);
					num4 = 0;
					goto IL_02ec;
				case 5:
				{
					int num8 = ((ByteBuf)(_buf)).ReadInt();
					((GameScene)(this)).SceneFeatures[num4] = num8;
					num4 += 1;
					goto IL_02ec;
				}
				case 2:
					((GameScene)(this)).MusicId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).Propertys = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0083;
				case 6:
					((GameScene)(this)).Terrain = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).PlayerTeamID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).ChallengeTeamID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).ChapterGenID = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).RoundTotal = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).PlayerLevel = (((ByteBuf)(_buf)).ReadInt());
					((GameScene)(this)).EnemyLevel = (((ByteBuf)(_buf)).ReadInt());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((GameScene)(this)).Story = (new int[num6]);
					num7 = 0;
					goto IL_009b;
				case 1:
					{
						if (num2 < num3)
						{
							num = 8;
							break;
						}
						return;
					}
					IL_02ec:
					num = 3;
					break;
					IL_0083:
					num = 1;
					break;
					IL_009b:
					num = 0;
					break;
				}
			}
		}

		public static GameScene DeserializeGameScene(ByteBuf _buf)
		{
			return new GameScene(_buf);
		}

		public override int GetTypeId()
		{
			return 1949749432;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CBasesScene)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CBasesScene)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[37];
			array[0] = "{ Id:";
			array[1] = ((CBasesScene)(this)).Id.ToString();
			array[2] = ",SceneReskey:";
			array[3] = ((CBasesScene)(this)).SceneReskey;
			array[4] = ",AdditiveSceneReskeys:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CBasesScene)(this)).AdditiveSceneReskeys));
			array[6] = ",IsDestoryImmediately:";
			array[7] = ((CBasesScene)(this)).IsDestoryImmediately.ToString();
			array[8] = ",SceneType:";
			array[9] = ((GameScene)(this)).SceneType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Desc:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((GameScene)(this)).Desc;
			array[12] = ",TeamDistance:";
			array[13] = ((GameScene)(this)).TeamDistance.ToString();
			array[14] = ",SceneFeatures:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IEnumerable<int>)(((GameScene)(this)).SceneFeatures));
			array[16] = ",Terrain:";
			array[17] = ((GameScene)(this)).Terrain.ToString();
			array[18] = ",PlayerTeamID:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((GameScene)(this)).PlayerTeamID.ToString();
			array[20] = ",ChallengeTeamID:";
			array[21] = ((GameScene)(this)).ChallengeTeamID.ToString();
			array[22] = ",ChapterGenID:";
			array[23] = ((GameScene)(this)).ChapterGenID.ToString();
			array[24] = ",RoundTotal:";
			array[25] = ((GameScene)(this)).RoundTotal.ToString();
			array[26] = ",PlayerLevel:";
			array[ExprUtility.Xor((1715253908), (1715253903))] = ((GameScene)(this)).PlayerLevel.ToString();
			array[28] = ",EnemyLevel:";
			array[29] = ((GameScene)(this)).EnemyLevel.ToString();
			array[0x23965891 ^ 597055631] = ",Story:";
			array[31] = StringUtil.CollectionToString((IEnumerable<int>)(((GameScene)(this)).Story));
			array[32] = ",MusicId:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((GameScene)(this)).MusicId.ToString();
			array[34] = ",Propertys:";
			array[35] = StringUtil.CollectionToString((IEnumerable<int>)(((GameScene)(this)).Propertys));
			array[36] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((GameScene)(this)).Desc.ToString();
		}
	}
}
