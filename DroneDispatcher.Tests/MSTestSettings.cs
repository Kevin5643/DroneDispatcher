// Parallel execution is disabled: several tests exercise CsvLogger, which writes to a shared
// dispatch_log.csv file. Running them in parallel causes genuine file-lock collisions between
// otherwise-unrelated tests, not a bug in the code under test.

