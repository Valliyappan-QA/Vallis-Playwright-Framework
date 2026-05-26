using NUnit.Framework;

// Enable running test fixtures in parallel
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Set maximum level of parallelism (adjust as needed)
[assembly: LevelOfParallelism(3)]
