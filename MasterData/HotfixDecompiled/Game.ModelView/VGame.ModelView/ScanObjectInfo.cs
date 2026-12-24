namespace VGame.ModelView
{
	[MemoryPackable(GenerateType.Object)]
	public struct ScanObjectInfo : IMemoryPackable<ScanObjectInfo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ScanObjectInfoFormatter : MemoryPackFormatter<ScanObjectInfo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScanObjectInfo value)
			{
				ScanObjectInfo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ScanObjectInfo value)
			{
				ScanObjectInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("objectId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("物体id", 0)]
		[MemoryPackOrder(0)]
		public int objectId;

		[fsSerializeAs("longPressType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("长按表现", 0)]
		[MemoryPackOrder(1)]
		public EScanObjectLongPressType longPressType;

		[fsSerializeAs("photoOrientation")]
		[Game.Base.UniScript.CanvasCore.Design.Name("拍照方向(仅拍照时有效)", 0)]
		[MemoryPackOrder(2)]
		public EPhotoOrientation photoOrientation;

		[MemoryPackIgnore]
		public bool IsPhotoPress => longPressType == (EScanObjectLongPressType)(1);

		static ScanObjectInfo()
		{
			ScanObjectInfo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_987_default;
			__obf_state_987_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EPhotoOrientation>)(new UnmanagedFormatter<EPhotoOrientation>()));
				return;
			__obf_state_987_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ScanObjectInfo[]>())
				{
					goto __obf_state_987_5;
				}
				goto IL_00c4;
			__obf_state_987_6:
				if (!MemoryPackFormatterProvider.IsRegistered<EPhotoOrientation>())
				{
					goto __obf_state_987_3;
				}
				return;
			__obf_state_987_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ScanObjectInfo>())
				{
					goto __obf_state_987_0;
				}
				goto IL_0052;
			__obf_state_987_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EScanObjectLongPressType>())
				{
					goto __obf_state_987_2;
				}
				goto IL_0042;
			__obf_state_987_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EScanObjectLongPressType>)(new UnmanagedFormatter<EScanObjectLongPressType>()));
				goto IL_0042;
			__obf_state_987_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScanObjectInfo>)(new ScanObjectInfoFormatter()));
				goto IL_0052;
			__obf_state_987_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ScanObjectInfo[]>)(new ArrayFormatter<ScanObjectInfo>()));
					goto IL_00c4;
				}
			IL_0042:
				goto __obf_state_987_6;
			IL_0052:
				goto __obf_state_987_7;
			IL_00c4:
				goto __obf_state_987_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ScanObjectInfo value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ScanObjectInfo value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ScanObjectInfo>(out value);
		}
	}
}
