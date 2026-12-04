using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public delegate void DropItemWay(World world, Entity dropItem, List<int> paramA, List<int> paramB);
