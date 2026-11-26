using System;
using System.Collections.Generic;
using UnityEngine;

namespace VirtualTexture;

public class PageTableAllocator
{
	private int maxLevel;

	private List<AddressBlock> blocks;

	private List<int>[] freeList;

	private Dictionary<uint, int> allocatedMap = new Dictionary<uint, int>();

	private PageTableAllocatorDebug _debugger;

	public PageTableAllocator(int maxLevel)
	{
		this.maxLevel = maxLevel;
		blocks = new List<AddressBlock>();
		freeList = new List<int>[maxLevel + 1];
		for (int i = 0; i <= maxLevel; i++)
		{
			freeList[i] = new List<int>();
		}
		AddressBlock item = new AddressBlock(0u, maxLevel);
		blocks.Add(item);
		freeList[maxLevel].Add(0);
	}

	public void AddDebugger()
	{
		if (_debugger == null)
		{
			_debugger = new PageTableAllocatorDebug(this);
		}
	}

	public PageTableAllocatorDebug GetDebugger()
	{
		return _debugger;
	}

	public void RegistDebugger(PageTableAllocatorDebug debugger)
	{
		_debugger = debugger;
	}

	public uint Alloc(int widthInTiles, int heightInTiles)
	{
		int num = Mathf.CeilToInt(Mathf.Log(Mathf.Max(widthInTiles, heightInTiles), 2f));
		for (int i = num; i <= maxLevel; i++)
		{
			if (freeList[i].Count > 0)
			{
				int num2 = freeList[i].get_Item(0);
				AddressBlock addressBlock = blocks.get_Item(num2);
				while (addressBlock.logSize > num)
				{
					Subdivide(num2);
					num2 = addressBlock.FirstChild;
					addressBlock = blocks.get_Item(num2);
				}
				addressBlock.State = BlockState.Allocated;
				freeList[addressBlock.logSize].Remove(num2);
				allocatedMap.set_Item(addressBlock.vAddress, num2);
				_debugger?.RecordAlloc(addressBlock.vAddress);
				return addressBlock.vAddress;
			}
		}
		return uint.MaxValue;
	}

	private void Subdivide(int index)
	{
		AddressBlock addressBlock = blocks.get_Item(index);
		int num = addressBlock.logSize - 1;
		uint vAddress = addressBlock.vAddress;
		freeList[addressBlock.logSize].Remove(index);
		addressBlock.State = BlockState.PartiallyFree;
		addressBlock.FirstChild = blocks.Count;
		for (int i = 0; i < 4; i++)
		{
			AddressBlock addressBlock2 = new AddressBlock(vAddress + (uint)(i << num * 2), num);
			addressBlock2.Parent = index;
			addressBlock2.NextSibling = ((i == 3) ? (-1) : (blocks.Count + 1));
			blocks.Add(addressBlock2);
			freeList[num].Add(blocks.Count - 1);
		}
	}

	public AddressBlock GetBlock(uint vAddress)
	{
		if (!allocatedMap.TryGetValue(vAddress, out var value))
		{
			throw new Exception("Invalid vAddress or not allocated!");
		}
		return blocks.get_Item(value);
	}

	public void Free(uint vAddress)
	{
		if (!allocatedMap.TryGetValue(vAddress, out var value))
		{
			throw new Exception("Invalid vAddress or not allocated!");
		}
		_debugger?.RecordFree(vAddress);
		AddressBlock addressBlock = blocks.get_Item(value);
		if (addressBlock.State != BlockState.Allocated)
		{
			throw new Exception("Block not allocated!");
		}
		addressBlock.State = BlockState.Free;
		freeList[addressBlock.logSize].Add(value);
		int parent = addressBlock.Parent;
		while (parent != -1)
		{
			AddressBlock addressBlock2 = blocks.get_Item(parent);
			bool flag = true;
			int firstChild = addressBlock2.FirstChild;
			for (int i = 0; i < 4; i++)
			{
				if (blocks.get_Item(firstChild + i).State != BlockState.Free)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				for (int j = 0; j < 4; j++)
				{
					freeList[blocks.get_Item(firstChild + j).logSize].Remove(firstChild + j);
					blocks.get_Item(firstChild + j).State = BlockState.Free;
				}
				addressBlock2.State = BlockState.Free;
				freeList[addressBlock2.logSize].Add(parent);
				parent = addressBlock2.Parent;
				continue;
			}
			addressBlock2.State = BlockState.PartiallyFree;
			break;
		}
	}
}
