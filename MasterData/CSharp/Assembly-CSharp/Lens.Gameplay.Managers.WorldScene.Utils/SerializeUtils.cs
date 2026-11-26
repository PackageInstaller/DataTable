using System;
using System.IO;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Utils;

public static class SerializeUtils
{
	public unsafe static byte[] NativeArrayToByteArray<T>(NativeArray<T> nativeArray) where T : unmanaged
	{
		if (!nativeArray.IsCreated)
		{
			throw new ArgumentException("nativeArray is not created");
		}
		long num = nativeArray.Length * UnsafeUtility.SizeOf<T>();
		byte[] array = new byte[num];
		fixed (byte* destination = array)
		{
			void* unsafePtr = nativeArray.GetUnsafePtr();
			UnsafeUtility.MemCpy(destination, unsafePtr, num);
		}
		return array;
	}

	public static byte[] NativeListToByteArray<T>(NativeList<T> nativeList) where T : unmanaged
	{
		if (!nativeList.IsCreated)
		{
			throw new ArgumentException("nativeList is not created");
		}
		return NativeArrayToByteArray(nativeList.AsArray());
	}

	public unsafe static NativeArray<T> ByteArrayToNativeArray<T>(byte[] bytes, int bias, int byteNum, Allocator allocator, string tagName) where T : unmanaged
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		int num = UnsafeUtility.SizeOf<T>();
		if (byteNum <= 0 || byteNum % num != 0)
		{
			throw new ArgumentException("bytes is not large enough");
		}
		NativeArray<T> nativeArray = NativeTagFactory.CreateArray<T>(byteNum / num, allocator, tagName);
		fixed (byte* source = &bytes[bias])
		{
			byte* unsafePtr = (byte*)nativeArray.GetUnsafePtr();
			UnsafeUtility.MemCpy(unsafePtr, source, byteNum);
		}
		return nativeArray;
	}

	public unsafe static NativeList<T> ByteArrayToNativeList<T>(byte[] bytes, int bias, int byteNum, Allocator allocator, string tagName) where T : unmanaged
	{
		if (byteNum == 0)
		{
			return new NativeList<T>(allocator);
		}
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		int num = UnsafeUtility.SizeOf<T>();
		if (byteNum <= 0 || byteNum % num != 0)
		{
			throw new ArgumentException("bytes is not large enough");
		}
		int num2 = byteNum / num;
		NativeList<T> nativeList = NativeTagFactory.CreateList<T>(num2, allocator, tagName);
		nativeList.ResizeUninitialized(num2);
		fixed (byte* source = &bytes[bias])
		{
			void* unsafePtr = nativeList.GetUnsafePtr();
			UnsafeUtility.MemCpy(unsafePtr, source, byteNum);
		}
		return nativeList;
	}

	public static void SerializeNativeArray<T>(BinaryWriter bw, NativeArray<T> nativeArray, bool writeSize = true) where T : unmanaged
	{
		byte[] array = NativeArrayToByteArray(nativeArray);
		if (writeSize)
		{
			bw.Write(array.Length);
		}
		bw.Write(array);
	}

	public static void SerializeNativeList<T>(BinaryWriter bw, NativeList<T> nativeList) where T : unmanaged
	{
		byte[] array = NativeListToByteArray(nativeList);
		bw.Write(array.Length);
		bw.Write(array);
	}

	public static NativeArray<T> DeserializeNativeArray<T>(BinaryReader br, Allocator allocator, string tagName) where T : unmanaged
	{
		try
		{
			int num = br.ReadInt32();
			return ByteArrayToNativeArray<T>(br.ReadBytes(num), 0, num, allocator, tagName);
		}
		catch (ArgumentException exception)
		{
			Debug.LogException(exception);
			return new NativeArray<T>(0, allocator);
		}
	}

	public static bool ReadToSpan(Stream stream, int start, int length, Span<byte> span, int bias)
	{
		stream.Seek(start, SeekOrigin.Begin);
		Span<byte> span2 = span.Slice(bias, length);
		int num;
		for (int i = 0; i < length; i += num)
		{
			num = stream.Read(span2.Slice(i));
			if (num <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public unsafe static NativeArray<T> ReadToNativeArray<T>(BinaryReader br, Allocator allocator, string tagName) where T : unmanaged
	{
		try
		{
			int num = br.ReadInt32();
			int num2 = UnsafeUtility.SizeOf<T>();
			if (num <= 0)
			{
				return NativeTagFactory.CreateArray<T>(0, allocator, tagName);
			}
			if (num % num2 != 0)
			{
				throw new ArgumentException("bytes is not large enough");
			}
			NativeArray<T> nativeArray = NativeTagFactory.CreateArray<T>(num / num2, allocator, tagName);
			void* unsafePtr = nativeArray.GetUnsafePtr();
			Span<byte> span = new Span<byte>(unsafePtr, num);
			int num3;
			for (int i = 0; i < num; i += num3)
			{
				num3 = br.BaseStream.Read(span.Slice(i));
				if (num3 == 0)
				{
					break;
				}
			}
			return nativeArray;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			return NativeTagFactory.CreateArray<T>(0, allocator, tagName);
		}
	}

	public static NativeList<T> DeserializeNativeList<T>(BinaryReader br, Allocator allocator, string tagName) where T : unmanaged
	{
		try
		{
			int num = br.ReadInt32();
			return ByteArrayToNativeList<T>(br.ReadBytes(num), 0, num, allocator, tagName);
		}
		catch (ArgumentException exception)
		{
			Debug.LogException(exception);
			return new NativeList<T>(0, allocator);
		}
	}

	public unsafe static void WriteStructUnsafe<T>(BinaryWriter writer, T value) where T : unmanaged
	{
		byte[] array = new byte[UnsafeUtility.SizeOf<T>()];
		fixed (byte* ptr = array)
		{
			*(T*)ptr = value;
		}
		writer.Write(array);
	}

	public unsafe static T ReadStructUnsafe<T>(BinaryReader reader) where T : unmanaged
	{
		int count = UnsafeUtility.SizeOf<T>();
		fixed (byte* ptr = reader.ReadBytes(count))
		{
			return *(T*)ptr;
		}
	}
}
