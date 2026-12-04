using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public delegate void DropItemPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam);
