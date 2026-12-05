# github-actions-learning
a sample project for learning about github actions. a couple hours of work, but this has been informative! i believe gitlab's systems are similar, which my work uses.
### contents
- a simple app for hashing a string
- a CI workflow to run tests
- a release workflow to build releases against tags
### CI workflow
- runs tests across linux and windows
- runs on each push to main
- summarizes results
- exports `.trx` as an artifact
- pull requests block on failing tests
### release workflow
- runs release on new `v*.*.*` tag
- automatically creates release across linux and windows
- re-runs tests, blocks on failure
- generates HMAC signed hashes using a secret
- releases can be disabled via `RELEASES_ENABLED` variable
### extras
- dependabot enabled
- uses new lockfiles syntax
- uses new branch rules for merging, no force pushes etc.