namespace cfg.virtual_skeleton_point
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterEffectVP : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("attach_id")]
		[LubanName("attach_id")]
		private int __attach_id;

		[fsSerializeAs("old_bone")]
		[LubanName("old_bone")]
		private string __old_bone;

		[fsSerializeAs("bone")]
		[LubanName("bone")]
		private string __bone;

		[fsSerializeAs("pos_x")]
		[LubanName("pos_x")]
		private FP __pos_x;

		[fsSerializeAs("pos_y")]
		[LubanName("pos_y")]
		private FP __pos_y;

		[fsSerializeAs("pos_z")]
		[LubanName("pos_z")]
		private FP __pos_z;

		[fsSerializeAs("rot_x")]
		[LubanName("rot_x")]
		private FP __rot_x;

		[fsSerializeAs("rot_y")]
		[LubanName("rot_y")]
		private FP __rot_y;

		[fsSerializeAs("rot_z")]
		[LubanName("rot_z")]
		private FP __rot_z;

		public const int __ID__ = 494381293;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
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

		public int AttachId
		{
			get
			{
				return __attach_id;
			}
			set
			{
				__attach_id = value;
			}
		}

		public string OldBone
		{
			get
			{
				return __old_bone;
			}
			set
			{
				__old_bone = value;
			}
		}

		public string Bone
		{
			get
			{
				return __bone;
			}
			set
			{
				__bone = value;
			}
		}

		public FP PosX
		{
			get
			{
				return __pos_x;
			}
			set
			{
				__pos_x = value;
			}
		}

		public FP PosY
		{
			get
			{
				return __pos_y;
			}
			set
			{
				__pos_y = value;
			}
		}

		public FP PosZ
		{
			get
			{
				return __pos_z;
			}
			set
			{
				__pos_z = value;
			}
		}

		public FP RotX
		{
			get
			{
				return __rot_x;
			}
			set
			{
				__rot_x = value;
			}
		}

		public FP RotY
		{
			get
			{
				return __rot_y;
			}
			set
			{
				__rot_y = value;
			}
		}

		public FP RotZ
		{
			get
			{
				return __rot_z;
			}
			set
			{
				__rot_z = value;
			}
		}

		public CCharacterEffectVP(ByteBuf _buf)
		{
			((CCharacterEffectVP)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterEffectVP)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).AttachId = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterEffectVP)(this)).OldBone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).Bone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCharacterEffectVP)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterEffectVP)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).AttachId = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterEffectVP)(this)).OldBone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).Bone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterEffectVP)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterEffectVP)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CCharacterEffectVP DeserializeCCharacterEffectVP(ByteBuf _buf)
		{
			return new CCharacterEffectVP(_buf);
		}

		public override int GetTypeId()
		{
			return 494381293;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[25];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CCharacterEffectVP)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CCharacterEffectVP)(this)).Name;
			array[4] = ",Desc:";
			array[5] = ((CCharacterEffectVP)(this)).Desc;
			array[6] = ",AttachId:";
			array[7] = ((CCharacterEffectVP)(this)).AttachId.ToString();
			array[8] = ",OldBone:";
			array[9] = ((CCharacterEffectVP)(this)).OldBone;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Bone:";
			array[11] = ((CCharacterEffectVP)(this)).Bone;
			array[12] = ",PosX:";
			array[13] = ((CCharacterEffectVP)(this)).PosX.ToString();
			array[14] = ",PosY:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCharacterEffectVP)(this)).PosY.ToString();
			array[16] = ",PosZ:";
			array[17] = ((CCharacterEffectVP)(this)).PosZ.ToString();
			array[18] = ",RotX:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((CCharacterEffectVP)(this)).RotX.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",RotY:";
			array[21] = ((CCharacterEffectVP)(this)).RotY.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",RotZ:";
			array[23] = ((CCharacterEffectVP)(this)).RotZ.ToString();
			array[24] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCharacterEffectVP)(this)).Name.ToString();
		}
	}
}
