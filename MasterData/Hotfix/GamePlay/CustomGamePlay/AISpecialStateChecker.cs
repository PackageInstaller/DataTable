using CSnap.Core;

namespace CustomGamePlay;

public delegate bool AISpecialStateChecker(World world, uint requestEntityId, uint sender, uint receiver, params object[] args);
