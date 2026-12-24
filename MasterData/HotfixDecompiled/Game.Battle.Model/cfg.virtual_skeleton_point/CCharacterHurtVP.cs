namespace cfg.virtual_skeleton_point
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterHurtVP : BeanBase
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

		public const int __ID__ = 1830233195;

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

		public CCharacterHurtVP(ByteBuf _buf)
		{
			((CCharacterHurtVP)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterHurtVP)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).OldBone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).Bone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCharacterHurtVP)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterHurtVP)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).OldBone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).Bone = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterHurtVP)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterHurtVP)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CCharacterHurtVP DeserializeCCharacterHurtVP(ByteBuf _buf)
		{
			return new CCharacterHurtVP(_buf);
		}

		public override int GetTypeId()
		{
			return 1830233195;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCharacterHurtVP)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CCharacterHurtVP)(this)).Name;
			array[4] = ",Desc:";
			array[5] = ((CCharacterHurtVP)(this)).Desc;
			array[6] = ",OldBone:";
			array[7] = ((CCharacterHurtVP)(this)).OldBone;
			array[8] = ",Bone:";
			array[9] = ((CCharacterHurtVP)(this)).Bone;
			array[10] = ",PosX:";
			array[11] = ((CCharacterHurtVP)(this)).PosX.ToString();
			array[12] = ",PosY:";
			array[13] = ((CCharacterHurtVP)(this)).PosY.ToString();
			array[14] = ",PosZ:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CCharacterHurtVP)(this)).PosZ.ToString();
			array[16] = ",RotX:";
			array[17] = ((CCharacterHurtVP)(this)).RotX.ToString();
			array[18] = ",RotY:";
			array[19] = ((CCharacterHurtVP)(this)).RotY.ToString();
			array[20] = ",RotZ:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CCharacterHurtVP)(this)).RotZ.ToString();
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCharacterHurtVP)(this)).Name.ToString();
		}
	}
}
