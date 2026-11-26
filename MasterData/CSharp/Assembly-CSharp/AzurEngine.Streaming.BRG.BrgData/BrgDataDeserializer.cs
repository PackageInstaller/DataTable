using System;
using System.Buffers;
using System.IO;
using Lens.Framework;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using YooAsset;

namespace AzurEngine.Streaming.BRG.BrgData;

public class BrgDataDeserializer
{
	private const int CopyBufferSize = 65536;

	private static FileStream OpenReadStream(string path, bool independent, out RawFileHandle rawHandle)
	{
		rawHandle = null;
		if (independent)
		{
			if (!File.Exists(path))
			{
				return null;
			}
			return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		if (!AzurAssets.CheckRawLocationValid(path))
		{
			return null;
		}
		rawHandle = AzurAssets.LoadRawFileSync(path);
		if (rawHandle == null || rawHandle.Status != EOperationStatus.Succeed)
		{
			rawHandle?.Release();
			rawHandle = null;
			return null;
		}
		string rawFilePath = rawHandle.GetRawFilePath();
		if (string.IsNullOrEmpty(rawFilePath) || !File.Exists(rawFilePath))
		{
			rawHandle.Release();
			rawHandle = null;
			return null;
		}
		return new FileStream(rawFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	private static void ReleaseRawHandle(RawFileHandle rawHandle)
	{
		rawHandle?.Release();
	}

	private unsafe static void CopyStreamToPtr(Stream stream, void* destPtr, long bytesToRead, string path)
	{
		if (bytesToRead <= 0)
		{
			return;
		}
		byte[] array = ArrayPool<byte>.Shared.Rent((int)Math.Min(bytesToRead, 65536L));
		try
		{
			byte* ptr = (byte*)destPtr;
			while (bytesToRead > 0)
			{
				int count = (int)Math.Min(bytesToRead, array.Length);
				int num = stream.Read(array, 0, count);
				if (num <= 0)
				{
					throw new EndOfStreamException("Unexpected end of file while reading '" + path + "'.");
				}
				fixed (byte* source = array)
				{
					UnsafeUtility.MemCpy(ptr, source, num);
				}
				ptr += num;
				bytesToRead -= num;
			}
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	public static NativeHashMap<TKey, TValue> Deserialize<TKey, TValue>(string filePath, Allocator allocator, bool independent = false) where TKey : unmanaged, IEquatable<TKey> where TValue : unmanaged
	{
		NativeHashMap<TKey, TValue> result = NativeTagFactory.CreateHashMap<TKey, TValue>(0, allocator, NativeTagId.BRGSceneRuntimeDatas);
		FileStream fileStream = OpenReadStream(filePath, independent, out var rawHandle);
		if (fileStream == null)
		{
			return result;
		}
		try
		{
			using (fileStream)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				int num = (result.Capacity = binaryReader.ReadInt32());
				for (int i = 0; i < num; i++)
				{
					TKey key = DeserializeStruct<TKey>(binaryReader);
					TValue item = DeserializeStruct<TValue>(binaryReader);
					result.TryAdd(key, item);
				}
				return result;
			}
		}
		finally
		{
			ReleaseRawHandle(rawHandle);
		}
	}

	private unsafe static T DeserializeStruct<T>(BinaryReader reader) where T : unmanaged
	{
		int num = UnsafeUtility.SizeOf<T>();
		byte[] array = reader.ReadBytes(num);
		if (array.Length != num)
		{
			throw new EndOfStreamException("Unexpected end of file while reading " + typeof(T).Name + ".");
		}
		T output;
		fixed (byte* ptr = array)
		{
			UnsafeUtility.CopyPtrToStructure<T>(ptr, out output);
		}
		return output;
	}

	public unsafe static NativeList<T> Deserialize<T>(string path, Allocator allocator, bool independent = false) where T : unmanaged
	{
		FileStream fileStream = OpenReadStream(path, independent, out var rawHandle);
		if (fileStream == null)
		{
			return default;
		}
		try
		{
			using (fileStream)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				int num = binaryReader.ReadInt32();
				_ = fileStream.Length;
				_ = fileStream.Position;
				long num2 = (long)num * (long)UnsafeUtility.SizeOf<T>();
				NativeList<T> result = NativeTagFactory.CreateList<T>(num, allocator, NativeTagId.BRGSceneRuntimeDatas);
				result.ResizeUninitialized(num);
				if (num2 > 0)
				{
					void* unsafePtr = result.AsArray().GetUnsafePtr();
					CopyStreamToPtr(fileStream, unsafePtr, num2, path);
				}
				return result;
			}
		}
		finally
		{
			ReleaseRawHandle(rawHandle);
		}
	}

	public unsafe static NativeArray<T> DeserializeArr<T>(string path, Allocator allocator, bool independent = false) where T : unmanaged
	{
		FileStream fileStream = OpenReadStream(path, independent, out var rawHandle);
		if (fileStream == null)
		{
			return default;
		}
		try
		{
			using (fileStream)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				int num = binaryReader.ReadInt32();
				_ = fileStream.Length;
				_ = fileStream.Position;
				long num2 = (long)num * (long)UnsafeUtility.SizeOf<T>();
				NativeArray<T> nativeArray = NativeTagFactory.CreateArray<T>(num, allocator, NativeTagId.BRGSceneRuntimeDatas);
				if (num2 > 0)
				{
					void* unsafePtr = nativeArray.GetUnsafePtr();
					CopyStreamToPtr(fileStream, unsafePtr, num2, path);
				}
				return nativeArray;
			}
		}
		finally
		{
			ReleaseRawHandle(rawHandle);
		}
	}

	public static (int length, int dataByteSize) GetArrayDataInfo(string path, bool independent = false)
	{
		FileStream fileStream = OpenReadStream(path, independent, out var rawHandle);
		if (fileStream == null)
		{
			return (length: 0, dataByteSize: 0);
		}
		try
		{
			using (fileStream)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				if (fileStream.Length <= 4)
				{
					return (length: 0, dataByteSize: 0);
				}
				int item = binaryReader.ReadInt32();
				long num = fileStream.Length - fileStream.Position;
				if (num > int.MaxValue)
				{
					throw new InvalidDataException("File '" + path + "' is too large.");
				}
				return (length: item, dataByteSize: (int)num);
			}
		}
		finally
		{
			ReleaseRawHandle(rawHandle);
		}
	}

	public unsafe static NativeArray<T> DeserializeRangeFromStreamingAssets<T>(string relativePath, int startIndex, int count, Allocator allocator) where T : unmanaged
	{
		if (count <= 0)
		{
			return NativeTagFactory.CreateArray<T>(0, allocator, NativeArrayOptions.ClearMemory, NativeTagId.BRGSceneRuntimeDatas);
		}
		if (startIndex < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex", "startIndex must be non-negative");
		}
		FileStream fileStream = OpenReadStream(relativePath, independent: false, out var rawHandle);
		if (fileStream == null)
		{
			throw new FileNotFoundException("Raw file '" + relativePath + "' is not valid.");
		}
		try
		{
			using (fileStream)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				if (fileStream.Length < 4)
				{
					throw new InvalidDataException("File '" + relativePath + "' is too small to contain length header.");
				}
				int num = binaryReader.ReadInt32();
				if (num <= 0 || startIndex >= num)
				{
					return NativeTagFactory.CreateArray<T>(0, allocator, NativeArrayOptions.ClearMemory, NativeTagId.BRGSceneRuntimeDatas);
				}
				int num2 = math.min(count, num - startIndex);
				NativeArray<T> nativeArray = NativeTagFactory.CreateArray<T>(num2, allocator, NativeArrayOptions.UninitializedMemory, NativeTagId.BRGSceneRuntimeDatas);
				long num3 = UnsafeUtility.SizeOf<T>();
				long offset = 4 + startIndex * num3;
				fileStream.Seek(offset, SeekOrigin.Begin);
				byte* unsafePtr = (byte*)nativeArray.GetUnsafePtr();
				CopyStreamToPtr(fileStream, unsafePtr, num3 * num2, relativePath);
				return nativeArray;
			}
		}
		finally
		{
			ReleaseRawHandle(rawHandle);
		}
	}
}
